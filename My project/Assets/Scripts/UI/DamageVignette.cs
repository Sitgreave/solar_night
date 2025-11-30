using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DamageVignette : MonoBehaviour
{
    public static DamageVignette Instance;

    [Header("UI")]
    public Image vignetteImage;

    [Header("Flash settings")]
    [Range(0f, 1f)] public float maxFlashAlpha = 0.5f;
    public float flashInDuration = 0.05f;
    public float flashOutDuration = 0.2f;

    private Coroutine _flashRoutine;
    private float _baseAlpha = 0f; // базовый уровень (например, от low HP)

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (vignetteImage == null)
            vignetteImage = GetComponent<Image>();

        if (vignetteImage != null)
        {
            var c = vignetteImage.color;
            c.a = 0f;
            vignetteImage.color = c;
        }
    }

    /// <summary>
    /// Короткая вспышка при получении урона
    /// </summary>
    public void PlayHitFlash()
    {
        if (vignetteImage == null) return;

        if (_flashRoutine != null)
            StopCoroutine(_flashRoutine);

        _flashRoutine = StartCoroutine(FlashCoroutine());
    }

    private IEnumerator FlashCoroutine()
    {
        // Вспышка вверх
        float t = 0f;
        while (t < flashInDuration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / flashInDuration);
            SetAlpha(Mathf.Lerp(_baseAlpha, maxFlashAlpha, k));
            yield return null;
        }

        // Плавное затухание обратно к базовому значению
        t = 0f;
        while (t < flashOutDuration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / flashOutDuration);
            SetAlpha(Mathf.Lerp(maxFlashAlpha, _baseAlpha, k));
            yield return null;
        }

        SetAlpha(_baseAlpha);
        _flashRoutine = null;
    }

    private void SetAlpha(float a)
    {
        if (vignetteImage == null) return;

        var c = vignetteImage.color;
        c.a = a;
        vignetteImage.color = c;
    }
    
    public void SetBaseIntensity(float value)
    {
        _baseAlpha = Mathf.Clamp01(value);
        if (_flashRoutine == null)
            SetAlpha(_baseAlpha);
    }
}
