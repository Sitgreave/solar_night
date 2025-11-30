using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Player;
using Unity.Cinemachine;

public class TakeDamageBehaviour : MonoBehaviour
{
    [SerializeField] private AudioBankPlayer _audioBankPlayer;
    public int HP => _health;
    [Header("Health")] [SerializeField] public int _maxHealth;
    private int _health;
    [Header("Invulnerability")] [SerializeField]
    private float _invulnerabilityTime = 0.2f;
    private bool _isInvulnerable;
    private CancellationTokenSource _invulCts;
    public event Action<float, Vector2> OnTakeDamage;
    public event Action OnDeath;
    public CinemachineImpulseSource damageImpulse;

    [Header("Audio")] [SerializeField] private EBankTypes _damageSoundType = EBankTypes.PlayerTakeDamage;

    
    [SerializeField] private bool isVignetteOnDamage = false;


    public void SetAudioBankPlayer(AudioBankPlayer player)
    {
        _audioBankPlayer = player;
    }

    public void SetDamageSoundType(EBankTypes type)
    {
        _damageSoundType = type;
    }

    public void Initialize(int healthMultiplier, bool player)
    {
        if (player)
        {
            _maxHealth = PlayerStats.MaxHealth * healthMultiplier;
        }
        else
        {
            _maxHealth = healthMultiplier;
        }

        _health = _maxHealth;
        _isInvulnerable = false;
    }

    public void GetDamage(int damage, Vector2 hitDirection)
    {
        if (_health <= 0f) return;
        if (_isInvulnerable) return;

        _health -= damage;

        // camera shake
        if (damageImpulse != null)
            damageImpulse.GenerateImpulse();


        if (DamageVignette.Instance != null  && isVignetteOnDamage)
        {
            DamageVignette.Instance.PlayHitFlash();
        }
        
        // Диагностический лог: кто и какой тип звука пытается проиграть
        if (_audioBankPlayer == null)
        {
            Debug.LogWarning($"[TakeDamageBehaviour] No AudioBankPlayer assigned. Tried to play {_damageSoundType}");
            _audioBankPlayer = GetComponent<AudioBankPlayer>();
        }
        else
        {
            Debug.Log($"[TakeDamageBehaviour] Playing damage sound: {_damageSoundType}");
        }

        if (_damageSoundType != EBankTypes.PlayerTakeDamage)
        {
            if (UnityEngine.Random.value <= 0.2f)
            {
                _audioBankPlayer?.Play(_damageSoundType);
            }
        }
        else
        {
            _audioBankPlayer?.Play(_damageSoundType);
        }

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