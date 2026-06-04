using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))] 
public class KnockBack : MonoBehaviour
{
    [SerializeField] private float knockBackForce = 1f; // сила отбрасывания
    [SerializeField] private float knockBackMoveTimeMax = 0.3f; // время, в течение которого объект будет отбрасываться

    private float _knockBackMoveTime;

    private Rigidbody2D _rb;

    public bool IsGettingKnockBack { get; private set; } // свойство для проверки, находится ли объект в состоянии отбрасывания 

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        _knockBackMoveTime -= Time.deltaTime; // уменьшаем время отбрасывания с течением времени
        if (_knockBackMoveTime < 0)
        {
            StopKnockBackMovement();
        }
    }

    public void GetKnockedBack(Transform damageSource)
    {
        IsGettingKnockBack = true; 
        _knockBackMoveTime = knockBackMoveTimeMax;

        // Вычисляем направление отбрасывания от источника урона к текущему объекту
        // Позиции объектов (через координаты) 
        Vector2 difference = (transform.position - damageSource.position).normalized * knockBackForce / _rb.mass;
        _rb.AddForce(difference, ForceMode2D.Impulse);
        // Добавляем силу отбрасывания к Rigidbody2D, используя режим импульса для мгновенного эффекта
    }

    /// <summary>
    /// Останавливает движение отбрасывания, устанавливая линейную скорость Rigidbody2D в ноль
    /// </summary>
    public void StopKnockBackMovement()
    {
        _rb.linearVelocity = Vector2.zero;
        IsGettingKnockBack = false;
    }
}
