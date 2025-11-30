using Player;
using UnityEngine;

namespace DefaultNamespace.Enemy
{
    public class EnemyEntity : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _spriteRenderer;
        public MovementController MovementController;
        public EnemyAttackModule EnemyAttackModule;
        public SimpleAIFollower Follower;
        public TakeDamageBehaviour TakeDamageBehaviour;
        public EnemyStatsData StatsData;
        public EnemyWeaponAimController EnemyWeaponAimController;
        public DamagableCollision DamagableCollision;

        public void Initialize(EnemyStatsData statsData, PlayerEntity playerEntity)
        {
            StatsData = statsData;
            _spriteRenderer.sprite = statsData.Sprite;
            MovementController.Initialize(StatsData.Speed);
            Follower.Initialize(playerEntity.playerMovement.transform, statsData.AttackRange);
            TakeDamageBehaviour.Initialize(statsData.Health);
            EnemyAttackModule.Initialize(statsData, playerEntity);
            EnemyWeaponAimController.Initialize(playerEntity.playerMovement.transform);
            DamagableCollision.Initialize(statsData);
            var animator = gameObject.AddComponent<Animator>();
            animator.runtimeAnimatorController = StatsData.AnimatorOverrideController;
            TakeDamageBehaviour.OnDeath += OnDead;
        }

        private void OnDead()
        {
            Follower.enabled = false;
            MovementController.enabled = false;
            TakeDamageBehaviour.OnDeath -= OnDead;
            TakeDamageBehaviour.enabled = false;
            EnemyAttackModule.enabled = false;
            DamagableCollision.enabled = false;
            EnemyWeaponAimController.enabled = false;
        }
    }
}