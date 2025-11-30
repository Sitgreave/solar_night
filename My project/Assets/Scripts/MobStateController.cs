using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace DefaultNamespace
{
    public class MobStateController : MonoBehaviour
    {
        [Header("Damage")] [SerializeField] private float _damageImpactTime = 0.2f;
        [SerializeField] private float _knockbackForce = 0.3f;
        [SerializeField] private float _damageKnockbackFactor = 0.015f;
        [SerializeField] private float _knockbackDuration = 0.08f;
        [Header("Death")] [SerializeField] private float _timeToRemoveBody = 5f;
        [Header("Refs")] [SerializeField] private TakeDamageBehaviour _takeDamageBehaviour;
        [SerializeField] private Collider2D _body;
        [SerializeField] private SpriteRenderer _bodySprite;
        private Color _defaultColor;
        private float _defaultScale;
        private CancellationTokenSource _destroyCts;

        private void Awake()
        {
            _defaultColor = _bodySprite.color;
            _defaultScale = _bodySprite.transform.localScale.x;
            transform.localScale = Vector3.one * _defaultScale;

            _destroyCts = new CancellationTokenSource();
        }

        private void OnEnable()
        {
            _takeDamageBehaviour.OnDeath += TransitionToDeath;
            _takeDamageBehaviour.OnTakeDamage += DamageImpact;
        }

        private void OnDisable()
        {
            _takeDamageBehaviour.OnDeath -= TransitionToDeath;
            _takeDamageBehaviour.OnTakeDamage -= DamageImpact;
            _destroyCts?.Cancel();
        }

        private void OnDestroy()
        {
            _destroyCts?.Cancel();
            _destroyCts?.Dispose();
        }

        // DAMAGE --------------------------------------------------------------
        private void DamageImpact(float damage, Vector2 hitDirection)
        {
            HitVisual();
            DoKnockback(hitDirection, damage);
        }

        private void HitVisual()
        {
            var tr = _body.transform;

            tr.DOKill();
            tr.localScale = Vector3.one * _defaultScale;

            tr.DOScale(_defaultScale * 0.9f, _damageImpactTime / 2f)
                    .SetEase(Ease.OutQuad)
                    .OnComplete(() =>
                            tr.DOScale(_defaultScale, _damageImpactTime / 2f).SetEase(Ease.OutQuad)
                    );

            var hitColor = new Color(1f, 0.6f, 0.6f);

            _bodySprite.DOColor(hitColor, _damageImpactTime / 2f)
                    .OnComplete(() => _bodySprite.DOColor(_defaultColor, _damageImpactTime / 2f));
        }

        private void DoKnockback(Vector2 hitDir, float damage)
        {
            if (hitDir.sqrMagnitude < 0.0001f)
                return;

            hitDir.Normalize();

            var force = Mathf.Min(
                    _knockbackForce + damage * _damageKnockbackFactor,
                    _knockbackForce * 4f
            );

            DOTween.Kill($"{gameObject.GetHashCode()}_knock");

            var target = (Vector2)transform.position + hitDir * force;
            var rb = _body.attachedRigidbody;

            if (rb != null)
                rb.MovePosition(target);
        }

        // DEATH ---------------------------------------------------------------
        private void TransitionToDeath()
        {
            _body.enabled = false;
            _ = AwaitAndRemoveBody(_destroyCts.Token);
        }

        private async UniTask AwaitAndRemoveBody(CancellationToken token)
        {
            try
            {
                var dur = _timeToRemoveBody * 0.9f;

                // создаём анимацию
                var seq = DOTween.Sequence();

                seq.Join(_bodySprite.DOFade(0, dur))
                        .SetEase(Ease.OutQuad);

                // ждём завершения секвенции (без AttachExternalCancellation)
                await seq.AsyncWaitForCompletion();

                // если отменили — выходим
                if (token.IsCancellationRequested)
                    return;

                if (this != null && gameObject != null)
                    gameObject.SetActive(false);
            }
            catch
            {
                // любые ошибки игнорим при уничтожении объекта
            }
        }
    }
}