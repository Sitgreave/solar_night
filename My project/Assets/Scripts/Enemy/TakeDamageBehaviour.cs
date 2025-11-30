using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class TakeDamageBehaviour : MonoBehaviour
{
    
    [SerializeField] AudioBankPlayer _audioBankPlayer;
    public int HP => _health;
    [Header("Health")] private int _maxHealth;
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
        // если неуязвим — урон не проходит, НЕ трогаем таймер
        if (_isInvulnerable) return;

        _health -= damage;
        _audioBankPlayer.Play(EBankTypes.PlayerTakeDamage);
        // урон проходит
        OnTakeDamage?.Invoke(_health, hitDirection);

        // включаем неуязвимость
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

        _isInvulnerable = true;

        // стопим старый токен
        _invulCts?.Cancel();

        _invulCts = new CancellationTokenSource();
        var token = _invulCts.Token;

        try
        {
            await UniTask.Delay(TimeSpan.FromSeconds(_invulnerabilityTime), cancellationToken: token);
        }
        catch
        {
            // ignored
        }

        // снимаем неуязвимость, если это всё ещё актуальный токен
        if (!token.IsCancellationRequested)
            _isInvulnerable = false;
    }

    private void OnDisable()
    {
        _invulCts?.Cancel();
        _invulCts = null;
        OnTakeDamage = null;
        OnDeath = null;
        _isInvulnerable = false;
    }
}