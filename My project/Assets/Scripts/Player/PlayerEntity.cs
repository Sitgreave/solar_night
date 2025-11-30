using DefaultNamespace;
using UnityEngine;

namespace Player
{
    public class PlayerEntity : MonoBehaviour
    {
        
        [SerializeField] private MovementController _playerMovement;
        [SerializeField] private WeaponPositionController _weaponPositionController;
        [SerializeField] private TakeDamageBehaviour _takeDamageBehaviour;
        [SerializeField] private MobStateController _mobStateController;
        public MovementController playerMovement => _playerMovement;
        public WeaponPositionController WeaponPositionController => _weaponPositionController;
        public TakeDamageBehaviour TakeDamageBehaviour => _takeDamageBehaviour;
        public MobStateController MobStateController => _mobStateController;

        public void Initialize()
        {
            _takeDamageBehaviour.OnDeath += OnDead;
            _playerMovement.enabled = true;
            _takeDamageBehaviour.enabled = true;
            _playerMovement.enabled = true;
            MobStateController.enabled = true;
            //
        }

        private void OnDead()
        {
            _takeDamageBehaviour.OnDeath -= OnDead;
            _playerMovement.enabled = false;
            _takeDamageBehaviour.enabled = false;
            _playerMovement.enabled = false;
            MobStateController.enabled = false;
            
        }
    }
}