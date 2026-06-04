using UnityEngine;

[RequireComponent(typeof(Animator))]
// добавляем атрибут RequireComponent, чтобы гарантировать, что на объекте будут компоненты Animator
[RequireComponent(typeof(SpriteRenderer))]
public class TricerVisual : MonoBehaviour
{
    [SerializeField] private EnemyAI _enemyAI;
    [SerializeField] private EnemyObject _enemyObject;
    //[SerializeField] private GameObject _enemyShadow;

    private Animator _animator;

    private const string IS_RUNNING = "IsRunning";
    private const string FOLLOWING_SPEED_MULTIPLIER = "FollowingSpeedMultiplier";
    private const string ATTACKING = "Attack";
    private const string HURT = "Hurt";
    private const string IS_DIE = "IsDie";

    SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        _enemyAI.OnEnemyAttacking += _enemyAI_OnEnemyAttacking; // подписка на событие
        _enemyObject.OnTakeHurt += _enemyObject_OnTakeHurt; 
        _enemyObject.OnDying += _enemyObject_OnDying;
    }

    //private void OnDestroy()
    //{
    //    _enemyAI.OnEnemyAttacking -= _enemyAI_OnEnemyAttacking;
    //}

    private void Update()
    {
        _animator.SetBool(IS_RUNNING, _enemyAI.IsRunning());
        _animator.SetFloat(FOLLOWING_SPEED_MULTIPLIER, _enemyAI.GetRoamingAnimationSpeed());
    }

    public void TriggerAttackAnimationTurnOff()
    {
        _enemyObject.PolygonColliderTurnOff();
    }

    public void TriggerAttackAnimationTurnOn()
    {
        _enemyObject.PolygonColliderTurnOn();
    }

    private void _enemyAI_OnEnemyAttacking(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(ATTACKING);
    }

    private void _enemyObject_OnTakeHurt(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(HURT);
    }

    private void _enemyObject_OnDying(object sender, System.EventArgs e)
    {
        _animator.SetBool(IS_DIE, true);
        _spriteRenderer.sortingOrder = -1; // устанавливаем отрицательный порядок сортировки, чтобы спрайт отображался позади других объектов на сцене
        // _enemyShadow.SetActive(false); // отключаем тень врага, чтобы она не отображалась после его смерти
    }

    private void OnDestroy()
    {
        _enemyAI.OnEnemyAttacking -= _enemyAI_OnEnemyAttacking; 
        _enemyObject.OnTakeHurt -= _enemyObject_OnTakeHurt;
        _enemyObject.OnDying -= _enemyObject_OnDying;
    }
}
