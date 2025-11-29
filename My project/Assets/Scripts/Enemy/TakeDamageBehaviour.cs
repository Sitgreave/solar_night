using System;
using UnityEngine;

public class TakeDamageBehaviour : MonoBehaviour
{
    [SerializeField] private int _maxHealth = 100;
    [SerializeField] private int _health = 100;
    [SerializeField] private bool _isPlayer;
    public event Action<float> OnTakeDamage;
    public event Action OnDeath;

    private void Awake()
    {
        if (_isPlayer)
        {
            var maxHealth = _maxHealth * PlayerStats.MaxHealthMultiplier;
            _maxHealth = (int)maxHealth;
        }

        _health = _maxHealth;
    }

    public void Initialize(int maxHealth)
    {
        _health = maxHealth;
        _maxHealth = maxHealth;
    }

    public void GetDamage(int damage)
    {
        if (_health <= 0f) return;

        _health -= damage;
        OnTakeDamage?.Invoke(_health);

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