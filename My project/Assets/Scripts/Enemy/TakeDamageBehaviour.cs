using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class TakeDamageBehaviour : MonoBehaviour
{
    [SerializeField] private AudioBankPlayer _audioBankPlayer;
    public int HP => _health;
    [Header("Health")] [SerializeField] private int _maxHealth;
    private int _health;
    [Header("Invulnerability")] [SerializeField]
    private float _invulnerabilityTime = 0.2f;
    private bool _isInvulnerable;
    private CancellationTokenSource _invulCts;
    public event Action<float, Vector2> OnTakeDamage;
    public event Action OnDeath;

    public void Initialize(int maxHealth)
    {
        _maxHealth = maxHealth;
        _health = maxHealth;
        _isInvulnerable = false;
    }

    public void GetDamage(int damage, Vector2 hitDirection)
    {
        if (_health <= 0f) return;
        if (_isInvulnerable) return; // не трогаем таймер, если уже в инвуле

        _health -= damage;

        _audioBankPlayer.Play(EBankTypes.PlayerTakeDamage);

        OnTakeDamage?.Invoke(_health, hitDirection);

        StartInvulnerability().Forget();

        if (_health <= 0f)
        {
            OnDeath?.Invoke();
        }
    }

    private async UniTaskVoid StartInvulnerability()
    {
        if (_invulnerabilityTime <= 0f)
            return;

        // СНАЧАЛА отменяем старый токен
        _invulCts?.Cancel();
        _invulCts = new CancellationTokenSource();
        var token = _invulCts.Token;

        // Только теперь включаем неуязвимость — безопасно
        _isInvulnerable = true;

        try
        {
            await UniTask.Delay(
                    TimeSpan.FromSeconds(_invulnerabilityTime),
                    cancellationToken: token
            );
        }
        catch
        {
            // отменён — игнорируем
        }

        // Токен был отменён новым вызовом — значит он устарел
        if (!token.IsCancellationRequested)
        {
            _isInvulnerable = false;
        }
    }

    private void OnDisable()
    {
        _invulCts?.Cancel();
        _invulCts = null;

        _isInvulnerable = false;

        OnTakeDamage = null;
        OnDeath = null;
    }
}