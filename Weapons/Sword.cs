using System;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Sword событие запускает
/// </summary>
public class Sword : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    public event EventHandler SwordAttackEvent;

    private PolygonCollider2D swordCollider;

    private void Awake()
    {
        swordCollider = GetComponent<PolygonCollider2D>();
    }

    private void Start()
    {
        AttackColliderTurnOff(); 
    }

    public void Attack()
    {
        AttackColliderTurnOffOn();
        SwordAttackEvent?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Отключает коллайдер меча, чтобы он не наносил урон, когда игрок не атакует
    /// </summary>
    public void AttackColliderTurnOff()
    {
        swordCollider.enabled = false;
    }

    private void AttackColliderTurnOn()
    {
        swordCollider.enabled = true;
    }

    /// <summary>
    /// Когда коллайдер меча сталкивается с коллайдером врага, наносим урон врагу и отключаем коллайдер меча, чтобы он не наносил урон повторно
    /// </summary>
    /// <param name="collision"></param>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out EnemyObject enemy))
        {
            enemy.TakeDamage(damage); // наносим урон врагу
            AttackColliderTurnOff(); // отключаем коллайдер меча, чтобы он не наносил урон повторно
        } 
    }

    private void AttackColliderTurnOffOn()
    {
        AttackColliderTurnOff();
        AttackColliderTurnOn();
    }
}
