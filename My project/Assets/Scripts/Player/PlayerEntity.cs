using UnityEngine;

namespace Player
{
    public class PlayerEntity : MonoBehaviour
    {
        [SerializeField] private MovementController _playerMovement;
        [SerializeField] private WeaponPositionController _weaponPositionController;
        
        public MovementController playerMovement => _playerMovement;
        public WeaponPositionController WeaponPositionController => _weaponPositionController;
        
    }
}