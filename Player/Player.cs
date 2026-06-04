using System;
using System.Collections;
using UnityEngine;

[SelectionBase] // выделяет главного героя при клике на него в редакторе
public class Player : MonoBehaviour
{
    public static Player instance { get; private set; } // синглтон для доступа к игроку из других классов
    public event EventHandler OnPlayerDeath;
    public event EventHandler OnBlinking;

    [SerializeField] private int maxHealth = 10;
    [SerializeField] private float damageRecovaryTime = 1f;
    [SerializeField] private float movingSpeed = 5f;
    // время, в течение которого игрок не может получить урон после получения предыдущего урона
    [Header("Dash Settings")]
    [SerializeField] private int dashSpeed = 3; // скорость рывка игрока (то, насколько быстро он будет двигаться во время рывка)
    [SerializeField] private float dashTime = 0.2f; // продолжительность рывка игрока 
    [SerializeField] private TrailRenderer trailRenderer; // компонент TrailRenderer для создания эффекта следа при рывке
    [SerializeField] private float dashCooldown = 0.5f; // время восстановления после рывка, определяет, как часто игрок может использовать рывок

    Vector2 inputVector;

    private Rigidbody2D _rb;
    private KnockBack _knockBack;

    private readonly float _minMovibgSpeed = 0.1f;
    private bool _isRunning = false;

    private int _nowHealth;
    private bool _canTakeDamage = true; // флаг для проверки, может ли игрок получить урон в данный момент
    private bool _isAlive; // флаг для проверки, жив ли игрок

    private float _originalMovingSpeed; // переменная для хранения оригинальной скорости движения игрока, чтобы восстановить ее после рывка
    private bool _isDashing; // флаг для проверки, находится ли игрок в состоянии рывка

    private Camera _mainCamera;

    private void Awake()
    {
        instance = this;
        _rb = GetComponent<Rigidbody2D>(); 
        _knockBack = GetComponent<KnockBack>();

        _mainCamera = Camera.main; // сохраняем ссылку на главную камеру для доступа к ней в дальнейшем

        _originalMovingSpeed = movingSpeed; 
    }

    private void Start()
    {
        _nowHealth = maxHealth;
        _canTakeDamage = true;
        _isAlive = true;

        GameInput.instance.OnPlayerAttackAction += GameInput_OnPlayerAttackAction; // подписываемся на событие атаки игрока
        GameInput.instance.OnPlayerDash += GameInput_OnPlayerDash; // подписываемся на событие рывка игрока
    }

    private void Update()
    {
        inputVector = GameInput.instance.GetMoveVector();
    }

    private void FixedUpdate()
    {
        if (_knockBack.IsGettingKnockBack) 
            return; // если игрок находится в состоянии отбрасывания, не обрабатываем движение

        HandleMove();
    }

    public bool IsAlive()
    {
        return _isAlive;
    }

    public bool IsRunning()
    {
        return _isRunning;
    }

    public Vector3 GetPlayerScreenPosition()
    {
        Vector3 playerScreenPosition = _mainCamera.WorldToScreenPoint(transform.position);
        return playerScreenPosition;
    }

    public void TakeDamage(Transform damageSource, int damage)
    {
        if (_canTakeDamage && _isAlive)
        {
            _canTakeDamage = false;
            _nowHealth = Mathf.Max(0, _nowHealth -= damage); // уменьшаем здоровье игрока, не позволяя ему стать меньше нуля
            Debug.Log(_nowHealth);
            _knockBack.GetKnockedBack(damageSource);

            OnBlinking?.Invoke(this, EventArgs.Empty);

            StartCoroutine(DamageRecoveryRoutine()); 
        }

        TrackDeath();
    }

    /// <summary>
    /// Корутин для восстановления возможности получать урон после получения предыдущего урона. 
    /// Ждет определенное время, а затем разрешает игроку снова получать урон, устанавливая флаг _canTakeDamage в true. 
    /// Это предотвращает мгновенное получение урона несколько раз подряд и дает игроку шанс отойти от источника урона.
    /// </summary>
    /// <returns></returns>
    private IEnumerator DamageRecoveryRoutine()
    {
        yield return new WaitForSeconds(damageRecovaryTime); // ждем время восстановления после получения урона
        _canTakeDamage = true; // разрешаем игроку снова получать урон
    }

    private void TrackDeath()
    {
        if (_nowHealth == 0 && _isAlive)
        {
            _isAlive = false; 
            _knockBack.StopKnockBackMovement(); // останавливаем отбрасывание, если игрок умер
            GameInput.instance.TurnOffMove(); 

            OnPlayerDeath?.Invoke(this, EventArgs.Empty); // вызываем событие смерти игрока
        }
    }

    private void GameInput_OnPlayerAttackAction(object sender, System.EventArgs e)
    {
        ActiveWeapon.instance.GetActiveWeapon().Attack(); // вызываем метод атаки активного оружия
    }

    private void HandleMove()
    {
        inputVector = inputVector.normalized; // чтобы движение было одинаковой скорости во всех направлениях
        _rb.MovePosition(_rb.position + inputVector * (movingSpeed * Time.fixedDeltaTime));

        if (Mathf.Abs(inputVector.x) > _minMovibgSpeed || Mathf.Abs(inputVector.y) > _minMovibgSpeed)
        {
            _isRunning = true;
        }
        else
        {
            _isRunning = false;
        }
    }

    private void GameInput_OnPlayerDash(object sender, System.EventArgs e)
    {
        Dash();
    }

    private void Dash()
    {
        if (!_isDashing)
            StartCoroutine(DashRoutine());
    }

    private IEnumerator DashRoutine()
    {
        _isDashing = true;
        movingSpeed *= dashSpeed; // увеличиваем скорость движения игрока на время рывка
        trailRenderer.emitting = true; // включаем эффект следа при рывке
        yield return new WaitForSeconds(dashTime); // ждем время рывка

        trailRenderer.emitting = false; 

        movingSpeed = _originalMovingSpeed; // восстанавливаем оригинальную скорость движения игрока после рывка

        yield return new WaitForSeconds(dashCooldown); // ждем время восстановления после рывка, прежде чем разрешить игроку снова использовать рывок
        _isDashing = false; 
    }

    private void OnDestroy()
    {
        GameInput.instance.OnPlayerAttackAction -= GameInput_OnPlayerAttackAction; 
    }
}