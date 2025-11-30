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
        public ProceduralSoundBank AudioBank;
        [SerializeField] private AudioBankPlayer _audioBankPlayer;

        public void Initialize(EnemyStatsData statsData, PlayerEntity playerEntity)
        {
            StatsData = statsData;
            _spriteRenderer.sprite = statsData.Sprite;
            MovementController.Initialize(StatsData.Speed);
            Follower.Initialize(playerEntity.playerMovement.transform, statsData.AttackRange);
            TakeDamageBehaviour.Initialize(statsData.Health, false);
            gameObject.SetActive(true);
            // assign audio bank in player if available
            AudioBank = statsData.EnemyAudioBank;

            if (_audioBankPlayer == null)
                _audioBankPlayer = GetComponent<AudioBankPlayer>();

            if (_audioBankPlayer != null && AudioBank != null)
            {
                _audioBankPlayer.SetBank(AudioBank);
                this.TakeDamageBehaviour?.SetAudioBankPlayer(_audioBankPlayer);
                // передаём персональный тип звука урона из данных врага
                this.TakeDamageBehaviour?.SetDamageSoundType(statsData.DamageSoundType);
            }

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
            this.TakeDamageBehaviour.OnDeath -= OnDead;
            this.TakeDamageBehaviour.enabled = false;
            EnemyAttackModule.enabled = false;
            DamagableCollision.enabled = false;
            EnemyWeaponAimController.enabled = false;
            gameObject.SetActive(false);
        }
    }
}