using Cysharp.Threading.Tasks;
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
            SpawnImmediate();
        }

        private void SpawnImmediate()
        {
            _currentPlayer = Instantiate(_playerPrefab);
            _currentPlayer.WeaponPositionController.Init(_currentPlayer.playerMovement.transform);
            _currentPlayer.WeaponPositionController.AddWeapon(PlayerStats.WeaponIds);
            _currentPlayer.playerMovement.Initialize(PlayerStats.MoveSpeed);
            _currentPlayer.TakeDamageBehaviour.Initialize(PlayerStats.MaxHealth);
            _camera.Follow = _currentPlayer.transform;
            _currentPlayer.Initialize();
        }

        /// <summary>
        /// Гарантированно дождётся появления игрока.
        /// </summary>
        public async UniTask<PlayerEntity> GetPlayerAsync()
        {
            // Если уже есть – сразу вернём
            if (_currentPlayer != null)
                return _currentPlayer;

            // Если вдруг спавн делается где-то позже – ждём
            await UniTask.WaitUntil(() => _currentPlayer != null);

            return _currentPlayer;
        }
    }
}