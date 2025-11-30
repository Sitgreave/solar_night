using DefaultNamespace.Upgrade;
using Player;
using Player.WeaponCreation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HPView : MonoBehaviour
{
    [SerializeField] private TMP_Text _playerHealth;
    [SerializeField] private PlayerSpawner _playerSpawner;
    [SerializeField] private Image _bar;
    [SerializeField] private Image _barOutline;
    private PlayerEntity _player;

    // Цвета при 100% HP
    private static readonly Color FullBarColor = new Color32(0x2B, 0xE6, 0x05, 255);
    private static readonly Color FullOutlineColor = new Color32(0x15, 0x63, 0x04, 255);

    // Цвета при 0% HP (опасная зона)
    private static readonly Color LowColor = new Color32(222, 0, 0, 255);

    private async void Start()
    {
        _player = await _playerSpawner.GetPlayerAsync();
        _player.TakeDamageBehaviour.OnTakeDamage += UpdateHp;
        UpdateHp(_player.TakeDamageBehaviour.HP);
    }

    private void UpdateHp(float hp, Vector2 _ = default)
    {
        float percentage = hp / UpgradeData.Instance.GetValue(EUpgradeType.HP) * _player.TakeDamageBehaviour._maxHealth;

        _bar.fillAmount = percentage;
        _playerHealth.text = Mathf.RoundToInt(percentage * 100f) + "%";

        // Плавная смена цвета
        //_barOutline.color = Color.Lerp(LowColor, FullBarColor, percentage);
        //_bar.color = Color.Lerp(LowColor, FullOutlineColor, percentage);
    }

    private void OnDestroy()
    {
        if (_player != null)
            _player.TakeDamageBehaviour.OnTakeDamage -= UpdateHp;
    }
}