using System.Collections;
using UnityEngine;

public class TransparencyDetection : MonoBehaviour
{
    private const float NON_TRANSPARENCY = 1.0f;

    [Range(0f, 1f)] 
    [SerializeField] private float transparencyValue = 0.8f;
    [SerializeField] private float fadeTime = 0.5f; // время, в течение которого будет появляться прозрачность

    
    SpriteRenderer _spriteRenderer;
    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    /// <summary>
    /// Метод считывания коллизии игрока и объекта
    /// </summary>
    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.GetComponent<Player>())
        {
            if (collider is CapsuleCollider2D)
                StartCoroutine(FadeRoutine(_spriteRenderer, fadeTime, _spriteRenderer.color.a, transparencyValue));
        }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.gameObject.GetComponent<Player>())
        {
            if (collider is CapsuleCollider2D)
                StartCoroutine(FadeRoutine(_spriteRenderer, fadeTime, _spriteRenderer.color.a, NON_TRANSPARENCY));
        }
    }

    /// <summary>
    /// Метод изменения прозрачности объекта
    /// </summary>
    /// <param name="spriteRenderer"></param>
    /// <param name="fadeTime"></param>
    /// <param name="startTransparenceValue">начальное время</param>
    /// <param name="endTransparenceValue">конечное время</param>
    /// <returns></returns>
    private IEnumerator FadeRoutine (SpriteRenderer spriteRenderer, float fadeTime, 
        float startTransparenceValue, float endTransparenceValue)
    {
        float passedTime = 0f; // время, которое прошло от начала прозрачности

        while (passedTime < fadeTime)
        {
            passedTime += Time.deltaTime;
            float newAlpha = Mathf.Lerp(startTransparenceValue, endTransparenceValue, passedTime / fadeTime);
            spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, 
                spriteRenderer.color.b, newAlpha);

            yield return null;
        }
    }
}
