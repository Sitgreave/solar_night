using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class TakeDamageBehaviour : MonoBehaviour
{
    [Header("Health")] private int _maxHealth;
    private int _health;
    [Header("Invulnerability")] [SerializeField]
    private float _invulnerabilityTime = 0.2f; // сек
    private bool _isInvulnerable;
    private CancellationTokenSource _invulCts;
    public event Action<float, Vector2> OnTakeDamage;
    public event Action OnDeath;

    public void Initialize(int maxHealth)
    {
        _maxHealth = maxHealth;
        _health = maxHealth;
    }

    public void GetDamage(int damage, Vector2 hitDirection)
    {
        if (_health <= 0f) return;
        if (_isInvulnerable) return;

        _health -= damage;
        OnTakeDamage?.Invoke(_health, hitDirection);

        StartInvulnerability().Forget();

        if (_health <= 0f)
        {
            OnDeath?.Invoke();
        }
    }

    private async UniTaskVoid StartInvulnerability()
    {
        if (_invulnerabilityTime <= 0f) return;

        _isInvulnerable = true;

        _invulCts?.Cancel();
        _invulCts = new CancellationTokenSource();

        try
        {
            await UniTask.Delay(
                    TimeSpan.FromSeconds(_invulnerabilityTime),
                    cancellationToken: _invulCts.Token
            );
        }
        catch
        {
            // ignored
        }

        if (_invulCts != null && !_invulCts.IsCancellationRequested)
        {
            _isInvulnerable = false;
        }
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