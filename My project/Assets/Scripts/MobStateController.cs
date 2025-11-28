using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace DefaultNamespace
{
    public class MobStateController : MonoBehaviour
    {
        [SerializeField] private TakeDamageBehaviour _takeDamageBehaviour;
        [SerializeField] private float _timeToRemoveBody = 5;
        [SerializeField] private Collider2D _body;

        private void Awake()
        {
            _takeDamageBehaviour.OnDeath += TransitionToDeath;
        }

        private void TransitionToDeath()
        {
            _body.enabled = false;
            _ = AwaitAndRemoveBody();
        }

        private async UniTask AwaitAndRemoveBody()
        {
            await UniTask.Delay(TimeSpan.FromSeconds(_timeToRemoveBody));
            gameObject.SetActive(false);
        }
    }
}