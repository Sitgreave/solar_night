using System;
using DG.Tweening;
using UnityEngine;

public class Drop : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerStats.Money++;
        transform.DOScale(new Vector3(0, 0, 0), .5f).OnComplete((() => Destroy(gameObject)));
    }
}