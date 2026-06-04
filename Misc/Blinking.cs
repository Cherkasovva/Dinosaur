using System.Runtime.CompilerServices;
using UnityEngine;

public class Blinking : MonoBehaviour
{
    [SerializeField] private MonoBehaviour damageObject; // объект, который будет получать урон игроку при контакте с ним
    [SerializeField] private Material blinkMaterial;// материал, который будет использоваться для мигания объекта
    [SerializeField] private float blinkPeriod = 0.2f; // продолжительность мигания объекта

    private float _blinkTimer; // таймер, который будет отслеживать время мигания объекта
    private Material _originalMaterial; // оригинальный материал объекта, который будет сохраняться для восстановления после мигания
    private SpriteRenderer _spriteRenderer; // компонент SpriteRenderer объекта, который будет использоваться для изменения материала объекта
    private bool _isBlinking; // флаг, который будет указывать, мигает ли объект в данный момент

    void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _originalMaterial = _spriteRenderer.material;

        _isBlinking = true;
    }

    private void Start()
    {
        if (damageObject is Player player)
        {
            player.OnBlinking += DamageObject_OnBlinking;
        }
    }

    private void Update()
    {
        if (_isBlinking)
        {
            _blinkTimer -= Time.deltaTime;
            if (_blinkTimer < 0)
            {
                SetOriginalMaterial();
            }
        }
    }

    public void StopBlink()
    {
        SetOriginalMaterial();
        _isBlinking = false;
    }

    /// <summary>
    /// Метод назначения original материала объекту после мигания, который будет вызываться при окончании таймера мигания
    /// </summary>
    private void SetOriginalMaterial()
    {
        _spriteRenderer.material = _originalMaterial;
    }

    /// <summary>
    /// Метод назначения blink материала объекту для начала мигания, который будет вызываться при получении урона игроком от объекта
    /// </summary>
    private void SetBlinkMaterial()
    { 
        _blinkTimer = blinkPeriod;
        _spriteRenderer.material = blinkMaterial;
    }

    private void DamageObject_OnBlinking(object sender, System.EventArgs e)
    {
        SetBlinkMaterial();
    }

    private void OnDestroy()
    {
        if (damageObject is Player player)
        {
            player.OnBlinking -= DamageObject_OnBlinking;
        }
    }
}
