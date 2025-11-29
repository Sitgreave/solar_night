using Unity.Cinemachine;
using UnityEngine;

namespace Player.WeaponCreation
{
    public class PlayerSpawner : MonoBehaviour
    {
        [SerializeField] private PlayerEntity _playerPrefab;
        [SerializeField] private CinemachineCamera _camera;
        private PlayerEntity _currentPlayer;

        private void Start()
        {
            _currentPlayer = Instantiate(_playerPrefab);
            _currentPlayer.WeaponPositionController.Init(_currentPlayer.playerMovement.transform);
            _currentPlayer.WeaponPositionController.AddWeapon(PlayerStats.WeaponIds);
            _currentPlayer.playerMovement.Initialize(PlayerStats.MoveSpeed);
            _currentPlayer.TakeDamageBehaviour.Initialize(PlayerStats.MaxHealth);
            _camera.Follow = _currentPlayer.transform;
            _currentPlayer.Initialize();
        }

        public bool TryGetPlayer(out PlayerEntity player)
        {
            if (_currentPlayer == null)
            {
                player = null;
                return false;
            }

            player = _currentPlayer;
            return true;
        }
    }
}