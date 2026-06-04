using System;
using UnityEngine;

[RequireComponent(typeof(PolygonCollider2D))]
// добавляем атрибут RequireComponent, чтобы гарантировать, что на объекте будет компонент PolygonCollider2D
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(EnemyAI))]
public class EnemyObject : MonoBehaviour
{
    [SerializeField] private EnemySO _enemySO;

    public event EventHandler OnTakeHurt;
    public event EventHandler OnDying;

    //[SerializeField] private int _maxHealth;
    private int _nowHealth;

    private PolygonCollider2D _polygonCollider2D;
    private BoxCollider2D _boxCollider2D;
    private EnemyAI _enemyAI;

    private void Awake()
    {
        _polygonCollider2D = GetComponent<PolygonCollider2D>();
        _boxCollider2D = GetComponent<BoxCollider2D>();
        _enemyAI = GetComponent<EnemyAI>();
    }

    private void Start()
    {
        //_nowHealth = _maxHealth;
        _nowHealth = _enemySO.enemyHealth;
    }

    private void OnTriggerStay2D(Collider2D collision) // принимает урон от игрока, если игрок находится в зоне действия коллайдера врага
    {
        // проверяем, есть ли у объекта, с которым произошло столкновение, компонент Player
        if (collision.transform.TryGetComponent(out Player player))
        {
            player.TakeDamage(transform, _enemySO.enemyDamageAmount);
        }
    }

    public void TakeDamage(int damage)
    {
        _nowHealth -= damage;
        OnTakeHurt?.Invoke(this, EventArgs.Empty);

        TrackDeath();
    }

    public void PolygonColliderTurnOff()
    {
        _polygonCollider2D.enabled = false;
    }

    public void PolygonColliderTurnOn()
    {
        _polygonCollider2D.enabled = true;
    }

    private void TrackDeath()
    {
        if (_nowHealth <= 0)
        {
            _boxCollider2D.enabled = false;
            _polygonCollider2D.enabled = false;

            _enemyAI.SetDyingState();

            OnDying?.Invoke(this, EventArgs.Empty);
        }
    }
}
