using UnityEngine;

namespace Player
{
    public class PlayerEntity : MonoBehaviour
    {
        [SerializeField] private PlayerMovement _playerMovement;
        [SerializeField] private WeaponPositionController _weaponPositionController;
        public PlayerMovement playerMovement => _playerMovement;
        public WeaponPositionController WeaponPositionController => _weaponPositionController;
    }
}