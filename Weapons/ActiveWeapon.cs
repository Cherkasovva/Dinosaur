using UnityEngine;

public class ActiveWeapon : MonoBehaviour
{
    // синглтон для доступа к активному оружию из других классов
    // используется синглтон, так как предполагается, что в игре будет только одно активное оружие в любой момент времени
    public static ActiveWeapon instance { get; private set; } 
    [SerializeField] private Sword sword;

    private void Awake()
    {
        instance = this;
    }

    private void Update()
    {
        if (Player.instance.IsAlive())
            AdjustWeaponFacingDirection();
    }

    public Sword GetActiveWeapon()
    {
        return sword;
    }

    /// <summary>
    /// Поворот оружия в зависимости от положения мыши относительно игрока, чтобы оно всегда было направлено в сторону мыши
    /// </summary>
    private void AdjustWeaponFacingDirection()
    {
        Vector3 mousePos = GameInput.instance.GetMousePosition();
        Vector3 playerPosition = Player.instance.GetPlayerScreenPosition();

        if (mousePos.x < playerPosition.x)
        {
            transform.rotation = Quaternion.Euler(0, 180, 0); // Повернуть оружие на 180 градусов по оси Y
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 0, 0); // Оставить оружие в исходном положении
        }
    }
}
