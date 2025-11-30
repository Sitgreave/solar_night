using Player;
using Player.WeaponCreation;
using TMPro;
using UnityEngine;

public class HPView : MonoBehaviour
{
    [SerializeField] private TMP_Text _playerHealth;
    [SerializeField] private PlayerSpawner _playerSpawner;
    private PlayerEntity _player;

    private async void Start()
    {
        _player = await _playerSpawner.GetPlayerAsync();
        _player.TakeDamageBehaviour.OnTakeDamage += UpdateHp;
        UpdateHp(_player.TakeDamageBehaviour.HP);
    }

    private void UpdateHp(float arg1, Vector2 arg2 = default)
    {
        _playerHealth.text = _player.TakeDamageBehaviour.HP.ToString();
    }

    private void OnDestroy()
    {
        if (_player == null) return;
        _player.TakeDamageBehaviour.OnTakeDamage -= UpdateHp;
    }
}