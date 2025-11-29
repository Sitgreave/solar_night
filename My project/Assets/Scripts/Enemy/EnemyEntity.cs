using Player;
using UnityEngine;

namespace DefaultNamespace.Enemy
{
    public class EnemyEntity : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _spriteRenderer;
        public MovementController MovementController;
        public SimpleAIFollower Follower;
        public TakeDamageBehaviour TakeDamageBehaviour;
        public EnemyStatsData StatsData;

        public void Initialize(EnemyStatsData statsData, PlayerEntity playerEntity)
        {
            StatsData = statsData;
            _spriteRenderer.sprite = statsData.Sprite;
            MovementController.Initialize(StatsData.Speed);
            Follower.Initialize(playerEntity.playerMovement.transform, statsData.AttackRange);
            TakeDamageBehaviour.Initialize(statsData.Health);
            TakeDamageBehaviour.OnDeath += OnDead;
        }

        private void OnDead()
        {
            Follower.enabled = false;
            MovementController.enabled = false;
            TakeDamageBehaviour.OnDeath -= OnDead;
            TakeDamageBehaviour.enabled = false;
        }
    }
}