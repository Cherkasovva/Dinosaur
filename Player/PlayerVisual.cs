using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    private const string IS_RUNNING = "IsRunning";
    private const string IS_DIE = "IsDie";

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Blinking _blinking;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        _blinking = GetComponent<Blinking>();
    }

    private void Start()
    {
        Player.instance.OnPlayerDeath += Player_OnPlayerDeath; // подписываемся на событие смерти игрока
    }

    private void Player_OnPlayerDeath(object sender, System.EventArgs e)
    {
        animator.SetBool(IS_DIE, true);
        _blinking.StopBlink();
    }

    private void Update()
    {
        animator.SetBool(IS_RUNNING, Player.instance.IsRunning());

        if (Player.instance.IsAlive())
            AdjustPlayerFacingDirection();
    }

    /// <summary>
    /// Поворот спрайта игрока в зависимости от положения мыши относительно игрока, чтобы он всегда смотрел в сторону мыши
    /// </summary>
    private void AdjustPlayerFacingDirection()
    {
        Vector3 mousePos = GameInput.instance.GetMousePosition();
        Vector3 playerPosition = Player.instance.GetPlayerScreenPosition();

        if (mousePos.x < playerPosition.x)
        {
            spriteRenderer.flipX = true;
        }
        else
        {
            spriteRenderer.flipX = false;
        }
    }

    private void OnDestroy()
    {
        Player.instance.OnPlayerDeath -= Player_OnPlayerDeath; 
    }
}
