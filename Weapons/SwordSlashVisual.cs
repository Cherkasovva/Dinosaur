using UnityEngine;

public class SwordSlashVisual : MonoBehaviour
{
    [SerializeField] private Sword sword;
    private Animator animator;
    private const string SLASH_TRIGGER_ATTACK = "Attack";

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        sword.SwordAttackEvent += Sword_OnSwordAttack;
    }

    private void Sword_OnSwordAttack(object sender, System.EventArgs e)
    {
        animator.SetTrigger(SLASH_TRIGGER_ATTACK);
    }

    private void OnDestroy()
    {
        sword.SwordAttackEvent -= Sword_OnSwordAttack;
    }
}
