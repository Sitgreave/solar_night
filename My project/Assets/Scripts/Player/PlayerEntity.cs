using UnityEngine;

namespace Player
{
    public class PlayerEntity : MonoBehaviour
    {
        [SerializeField] private MovementController _playerMovement;
        [SerializeField] private WeaponPositionController _weaponPositionController;
        [SerializeField] private TakeDamageBehaviour _takeDamageBehaviour;
        
        public MovementController playerMovement => _playerMovement;
        public WeaponPositionController WeaponPositionController => _weaponPositionController;
        public TakeDamageBehaviour TakeDamageBehaviour => _takeDamageBehaviour;
        
    }
}