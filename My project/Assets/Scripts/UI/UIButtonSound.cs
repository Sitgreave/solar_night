using UnityEngine;
using UnityEngine.EventSystems;

public class UIButtonSound : MonoBehaviour, IPointerClickHandler
{
    public bool useCustomClip = false;
    public AudioClip customClip;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (useCustomClip && customClip != null)
        {
            // кастомный звук
            PlayCustom();
        }
        else
        {
            // общий стандартный клик
            if (UISoundManager.Instance != null)
                UISoundManager.Instance.PlayClick();
        }
    }

    private void PlayCustom()
    {
        if (UISoundManager.Instance == null) return;

        // небольшой хак, если хочешь именно свой клип:
        var source = UISoundManager.Instance.GetComponent<AudioSource>();
        if (source != null)
            source.PlayOneShot(customClip);
    }
}