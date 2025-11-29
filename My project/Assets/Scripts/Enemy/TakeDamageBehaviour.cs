using System;
using UnityEngine;

public class TakeDamageBehaviour : MonoBehaviour
{
    [SerializeField] private int _maxHealth = 100;
    [SerializeField] private int _health = 100;
    [SerializeField] AudioBankPlayer _audioBankPlayer;
    public event Action<float, Vector2> OnTakeDamage;
    public event Action OnDeath;

    public void Initialize(int maxHealth)
    {
        _health = maxHealth;
        _maxHealth = maxHealth;
    }

    public void GetDamage(int damage, Vector2 hitDirection)
    {
        if (_health <= 0f) return;
        
        _health -= damage;
        _audioBankPlayer.Play(EBankTypes.PlayerTakeDamage);
        OnTakeDamage?.Invoke(_health, hitDirection);

        if (_health <= 0f)
        {
            OnDeath?.Invoke();
        }
    }

    private void OnDisable()
    {
        OnDeath = null;
        OnTakeDamage = null;
    }
}