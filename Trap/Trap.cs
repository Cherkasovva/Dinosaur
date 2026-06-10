using System;
using UnityEngine;

public class Trap : MonoBehaviour
{
    [SerializeField] private int damage = 5;
    
    private CapsuleCollider2D _capsuleCollider2D;
    private EnemyAI _enemyAI;
    private float _nextAttackTime = 0f; // время, когда ловушка снова сработает

    public EventHandler OnTrapPoofForAnimation;

    void Start()
    {
        
    }

    void Awake()
    {
        _capsuleCollider2D = GetComponent<CapsuleCollider2D>();
        _capsuleCollider2D.isTrigger = true; 
        // устанавливаем коллайдер в режим триггера, чтобы он не взаимодействовал физически
        // с другими объектами, а только вызывал события при столкновении
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out Player player))
        {
            if (Time.time >= _nextAttackTime) // проверяем, может ли ловушка снова сработать
            {
                player.TakeDamage(transform, damage);
                OnTrapPoofForAnimation?.Invoke(this, EventArgs.Empty);
                _nextAttackTime = Time.time + 1f;
                // устанавливаем время, когда ловушка снова сможет нанести урон
            }
        }
    }
}
