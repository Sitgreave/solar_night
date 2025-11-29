using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace DefaultNamespace
{
    public class MobStateController : MonoBehaviour
    {
        [SerializeField] private TakeDamageBehaviour _takeDamageBehaviour;
        [SerializeField] private float _timeToRemoveBody = 5;
        [SerializeField] private float _damageImactTime = .2f;
        [SerializeField] private Collider2D _body;
        [SerializeField] private SpriteRenderer _bodySprite;
        [SerializeField] private IInputProvider _inputProvider;
        private Color _color;
        private float _scale;

        private void Awake()
        {
            _takeDamageBehaviour.OnDeath += TransitionToDeath;
            _takeDamageBehaviour.OnTakeDamage += DamageImpact;
            _color = _bodySprite.color;
            _inputProvider = GetComponent<IInputProvider>();
            _scale = _bodySprite.transform.localScale.x;
        }

        private void Update()
        {
            if (_inputProvider == null) return;

            var dir = _inputProvider.GetMoveDirection();
            SetLookDirection(dir);
        }

        public void SetLookDirection(Vector2 lookDir)
        {
            if (lookDir.sqrMagnitude < 0.0001f)
                return;

            _bodySprite.flipX = lookDir.x switch
            {
                    > 0 => true,
                    < 0 => false,
                    _ => _bodySprite.flipX
            };
        }

        private void DamageImpact(float damage)
        {
            var transform = _body.transform;
            transform.DOPunchScale(-new Vector3(0.1f, 0.1f, 0.1f), _damageImactTime);
            var hitColor = new Color(1f, 0.6f, 0.6f);

            _bodySprite.DOColor(hitColor, _damageImactTime / 2).OnComplete(() =>
            {
                _bodySprite.DOColor(_color, _damageImactTime / 2);
            });
        }

        private void TransitionToDeath()
        {
            _body.enabled = false;
            _ = AwaitAndRemoveBody();
        }

        private async UniTask AwaitAndRemoveBody()
        {
            _bodySprite.DOFade(0, _timeToRemoveBody * .99f);
            _body.gameObject.transform.DOScale(0, _timeToRemoveBody * .99f);
            await UniTask.Delay(TimeSpan.FromSeconds(_timeToRemoveBody));
            gameObject.SetActive(false);
        }
    }
}