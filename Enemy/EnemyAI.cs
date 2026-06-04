using DinoAdventure.Utils;
using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.LowLevel;
public class EnemyAI : MonoBehaviour
{
    [SerializeField] private State _startingState;

    // расстояние блуждания
    [SerializeField] private float roamingDistanceMax = 7f; 
    [SerializeField] private float roamingDistanceMin = 3f;
    // время, в течение которого враг будет находиться в состоянии "бродить"
    [SerializeField] private float roamingTimeMax = 2f;

    [SerializeField] private bool isFollowingEnemy = false;
    [SerializeField] private float followingDistance = 3f; // расстояние, на котором враг начинает преследовать игрока
    [SerializeField] private float followingSpeedMultiplier = 2f;
    // множитель скорости, который будет применяться к скорости врага, когда он находится в состоянии "преследовать",
    // чтобы он двигался быстрее, чем в состоянии "бродить"

    [SerializeField] private bool isAttackingEnemy = false;
    [SerializeField] private float attackingDistance = 1f; // расстояние, на котором враг начинает атаковать игрока
    [SerializeField] private float attackingPeriod = 2f; // время между атаками врага, определяет, как часто враг может атаковать игрока
    private float _nextAttackTime = 0f; // время, когда враг сможет совершить следующую атаку, используется для ограничения частоты атак врага

    private NavMeshAgent _navMeshAgent;
    private State _nowState;
    private float _roamingTimer;
    private Vector3 _roamPosition;
    private Vector3 _startingPosition;

    private float _roamingSpeed; 
    private float _followingSpeed; 

    private float _nextCheckDirectionTime = 0f; 
    // время, когда враг сможет снова проверить направление своего движения
    private float _checkDirectionPeriod = 0.1f;
    // период между проверками направления врага, определяет, как часто враг будет проверять направление своего движения
    private Vector3 _lastPosition;

    public event EventHandler OnEnemyAttacking;

    private enum State
    {
        Idle,
        Roaming, 
        Following,
        Attacking,
        Dying
    }

    //private void Start()
    //{
    //    startingPosition = transform.position; // сохраняем начальную позицию врага
    //}

    private void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _navMeshAgent.updateRotation = false; // отключаем автоматическое вращение агента
        _navMeshAgent.updateUpAxis = false; // отключаем автоматическое обновление оси Y
        _nowState = _startingState;

        _roamingSpeed = _navMeshAgent.speed; // сохраняем начальную скорость агента, которая будет использоваться для состояния "бродить"
        _followingSpeed = _navMeshAgent.speed * followingSpeedMultiplier; 
        // вычисляем скорость для состояния "преследовать"
    }

    private void Update()
    {
        StateHandler();
        MoveDirectionHandler();
    }

    public void SetDyingState()
    {
        _navMeshAgent.ResetPath();
        _nowState = State.Dying; // устанавливаем состояние врага на "умирать", чтобы он перестал двигаться и атаковать
    }

    private void StateHandler()
    {
        switch (_nowState)
        {
            case State.Roaming:
                _roamingTimer -= Time.deltaTime;
                // Time.deltaTime - время, прошедшее с последнего кадра, используется для корректного уменьшения времени в состоянии "бродить"

                if (_roamingTimer < 0)
                {
                    Roaming();
                    _roamingTimer = roamingTimeMax;
                }
                CheckNowState();
                break;
            case State.Following:
                FollowingTarget();
                CheckNowState();
                break;
            case State.Attacking:
                AttackingTarget();
                CheckNowState();
                break;
            case State.Dying:
                break;
            default:
            case State.Idle:
                break;
        }
    }

    private void FollowingTarget()
    {
        _navMeshAgent.SetDestination(Player.instance.transform.position); 
        // устанавливаем позицию игрока в качестве цели для врага, чтобы он начал двигаться в направлении игрока
    }

    /// <summary>
    /// Возвращает текущее значение ускорения
    /// </summary>
    /// <returns></returns>
    public float GetRoamingAnimationSpeed()
    {
        return _navMeshAgent.speed / _roamingSpeed;
    }

    private void CheckNowState()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, Player.instance.transform.position);
        // вычисляем расстояние между врагом и игроком, чтобы определить, должен ли враг продолжать преследовать игрока или вернуться к состоянию "бродить"

        State new_state = State.Roaming;

        // если враг находится в состоянии "преследовать" и расстояние до игрока меньше или
        // равно заданному расстоянию преследования, враг продолжает преследовать игрока
        if (isFollowingEnemy)
        {
            if (distanceToPlayer <= followingDistance)
            {
                new_state = State.Following;
            }
        }

        if (isAttackingEnemy)
        {
            if (distanceToPlayer <= attackingDistance)
            {
                if (Player.instance.IsAlive())
                {
                    new_state = Player.instance.IsAlive() ? State.Attacking : State.Roaming;
                }
            }
        }

        if (Player.instance.IsAlive() == false)
        {
            new_state = State.Roaming;
        }

        if (new_state != _nowState)
        {
            if (new_state == State.Following)
            {
                _navMeshAgent.ResetPath(); // сбрасываем текущий путь агента, чтобы он мог начать преследовать игрока без задержек
                _navMeshAgent.speed = _followingSpeed; // устанавливаем скорость для состояния "преследовать"
            }
            else if (new_state == State.Roaming)
            {
                _roamingTimer = 0f; // сбрасываем время в состоянии "бродить", чтобы враг мог сразу начать выбирать новые точки назначения
                _navMeshAgent.speed = _roamingSpeed;
            }
            else if (new_state == State.Attacking)
            {
                _navMeshAgent.ResetPath(); 
            }

            _nowState = new_state; // обновляем текущее состояние врага на новое состояние, которое было определено на основе расстояния до игрока
        }
    }

    public bool IsRunning()
    {
        if (_navMeshAgent.velocity == Vector3.zero) 
        // если враг не движется, его скорость будет равна нулю, и он не будет считаться "бегающим"
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    private void AttackingTarget()
    {
        if (Time.time >= _nextAttackTime) // если время следующей атаки пришло
        {
            OnEnemyAttacking?.Invoke(this, EventArgs.Empty);
            _nextAttackTime = Time.time + attackingPeriod; 
        }
    }

    /// <summary>
    /// Направление движения врага, чтобы он всегда смотрел в сторону своей цели, 
    /// будь то его точка назначения в состоянии "бродить" или позиция игрока в состоянии "преследовать" и "атаковать"
    /// </summary>
    private void MoveDirectionHandler()
    {
        if (Time.time > _nextCheckDirectionTime)
        {
            if (IsRunning())
            {
                ChangeFacingDirection(_lastPosition, transform.position);
            }

            else if (_nowState == State.Attacking)
            {
                ChangeFacingDirection(transform.position, Player.instance.transform.position);
            }

            _lastPosition = transform.position;
            _nextCheckDirectionTime = Time.time + _checkDirectionPeriod;
        }
    }

    private void Roaming()
    {
        _startingPosition = transform.position; 
        // обновляем начальную позицию врага, чтобы он мог выбирать новые точки назначения в пределах заданного диапазона от своей текущей позиции

        _roamPosition = GetRoamingPosition();

        _navMeshAgent.SetDestination(_roamPosition); // устанавливаем новую точку назначения для врага, чтобы он начал двигаться в направлении этой точки
    }

    /// <summary>
    /// Новый рандомный пункт назначения для врага, который находится в пределах заданного диапазона от его текущей позиции
    /// </summary>
    /// <returns></returns>
    private Vector3 GetRoamingPosition()
    {
        return _startingPosition + Utils.GetRandomDir() * UnityEngine.Random.Range(roamingDistanceMin, roamingDistanceMax);
    }

    /// <summary>
    /// Поворот врага в направлении его движения, чтобы он всегда смотрел в сторону своей цели
    /// </summary>
    /// <param name="nowPosition">текущая позиция</param>
    /// <param name="targetPosition">новая позиция</param>
    private void ChangeFacingDirection(Vector3 nowPosition, Vector3 targetPosition)
    {
        if (nowPosition.x > targetPosition.x)
        {
            transform.rotation = Quaternion.Euler(0, -180, 0);
            // если враг находится правее цели, он будет смотреть влево (вращение на 180 градусов по оси Y)
        }
        else 
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }
}
