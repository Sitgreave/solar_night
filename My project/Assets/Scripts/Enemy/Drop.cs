using System;
using DG.Tweening;
using UnityEngine;

public class Drop : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioClip _pickupClip;
    [SerializeField] [Range(0f, 1f)] private float _pickupVolume = 1f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        // play pickup sound if assigned
        if (_pickupClip != null)
        {
            AudioSource.PlayClipAtPoint(_pickupClip, transform.position, _pickupVolume);
        }

        PlayerStats.Money++;
        transform.DOScale(new Vector3(0, 0, 0), .5f).OnComplete((() => Destroy(gameObject)));
    }
}