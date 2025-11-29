using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace DefaultNamespace
{
    public class MobStateController : MonoBehaviour
    {
        [Header("Damage")] [SerializeField] private float _damageImpactTime = 0.2f;
        [SerializeField] private float _knockbackForce = 0.3f; // базовая сила
        [SerializeField] private float _damageKnockbackFactor = 0.015f; // вклад урона
        [SerializeField] private float _knockbackDuration = 0.08f;
        [Header("Death")] [SerializeField] private float _timeToRemoveBody = 5f;
        [Header("Refs")] [SerializeField] private TakeDamageBehaviour _takeDamageBehaviour;
        [SerializeField] private Collider2D _body;
        [SerializeField] private SpriteRenderer _bodySprite;
        [SerializeField] private IInputProvider _inputProvider;
        private Color _defaultColor;
        private float _defaultScale;

        private void Awake()
        {
            _inputProvider = GetComponent<IInputProvider>();
            _defaultColor = _bodySprite.color;
            _defaultScale = _bodySprite.transform.localScale.x;
            transform.localScale = Vector3.one * _defaultScale;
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
        }

        private void Update()
        {
            if (_inputProvider == null) return;

            var dir = _inputProvider.GetMoveDirection();
            SetLookDirection(dir);
        }

        private void SetLookDirection(Vector2 lookDir)
        {
            if (lookDir.sqrMagnitude < 0.0001f)
                return;

            _bodySprite.flipX = lookDir.x > 0;
        }

        // ----------- DAMAGE IMPACT + KNOCKBACK -----------
        private void DamageImpact(float damage, Vector2 hitDirection)
        {
            HitVisual();
            DoKnockback(hitDirection, damage);
        }

        private void HitVisual()
        {
            var tr = _body.transform;

            // scale punch
            tr.DOPunchScale(-new Vector3(0.1f, 0.1f, 0.1f), _damageImpactTime);

            // color flash
            var hitColor = new Color(1f, 0.6f, 0.6f);

            _bodySprite.DOColor(hitColor, _damageImpactTime / 2f)
                    .OnComplete(() => { _bodySprite.DOColor(_defaultColor, _damageImpactTime / 2f); });
        }

        private void DoKnockback(Vector2 hitDir, float damage)
        {
            if (hitDir.sqrMagnitude < 0.0001f)
                return;

            hitDir.Normalize();

            // Итоговая сила = базовая + часть от урона
            var force = _knockbackForce + damage * _damageKnockbackFactor;

            // Можно ограничить максимум (чтобы криты не выкидывали за экран)
            force = Mathf.Min(force, _knockbackForce * 4f);

            var start = transform.position;
            var target = start + (Vector3)(hitDir * force);

            DOTween.Kill($"{gameObject.GetHashCode()}_knock");

            transform.DOMove(target, _knockbackDuration)
                    .SetEase(Ease.OutQuad)
                    .SetId($"{gameObject.GetHashCode()}_knock")
                    .OnComplete(() =>
                    {
                        transform.DOMove(start, _knockbackDuration * 0.7f)
                                .SetEase(Ease.OutQuad)
                                .SetId($"{gameObject.GetHashCode()}_knock");
                    });
        }

        // ----------- DEATH -----------
        private void TransitionToDeath()
        {
            _body.enabled = false;
            _ = AwaitAndRemoveBody();
        }

        private async UniTask AwaitAndRemoveBody()
        {
            var dur = _timeToRemoveBody * 0.9f;

            var t = _bodySprite.transform;
            t.localScale = Vector3.one; // гарантированное центрирование

            // красивое исчезновение
            var seq = DOTween.Sequence();

            seq.Join(_bodySprite.DOFade(0, dur))
                    .Join(t.DOScale(0.7f, dur))
                    .SetEase(Ease.OutQuad);

            await seq.AsyncWaitForCompletion();

            gameObject.SetActive(false);
        }
    }
}