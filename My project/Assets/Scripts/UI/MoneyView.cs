using System;
using Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class MoneyView : MonoBehaviour
{
    [SerializeField] private TMP_Text _moneyText;
    [SerializeField] private Image _moneyImage;
    private int _prevAmount;
    private Tween _pulseTween;

    private void Start()
    {
        _prevAmount = PlayerStats.Money;
        _moneyText.text = _prevAmount.ToString();
    }

    private void Update()
    {
        var current = PlayerStats.Money;
        if (current == _prevAmount) return;

        // обновили текст
        _moneyText.text = current.ToString();

        // небольшая анимация (пульсация)
        PlayPulse();

        _prevAmount = current;
    }

    private void PlayPulse()
    {
        _pulseTween?.Kill(true);

        // чуть увеличиваем и возвращаем обратно
        var t = 0.15f;

        _pulseTween = _moneyImage.transform
                .DOScale(1.1f, t)
                .SetEase(Ease.OutQuad)
                .OnComplete(() => { _moneyImage.transform.DOScale(1f, t).SetEase(Ease.InQuad); });
    }
}