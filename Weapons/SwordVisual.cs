using UnityEngine;

/// <summary>
/// Подписывается на событие атаки меча и запускает анимацию атаки
/// </summary>
public class SwordVisual : MonoBehaviour
{
    [SerializeField] private Sword sword;
    private Animator animator;
    private const string ATTACK_TRIGGER = "Attack";

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        sword.SwordAttackEvent += Sword_OnSwordAttack;
    }

    public void TriggerAndAttckAnimation()
    {
        sword.AttackColliderTurnOff();
    }

    private void Sword_OnSwordAttack(object sender, System.EventArgs e)
    {
        animator.SetTrigger(ATTACK_TRIGGER);
    }

    private void OnDestroy()
    {
        sword.SwordAttackEvent -= Sword_OnSwordAttack;
    }
}
