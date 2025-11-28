using System;
using UnityEngine;

public class TakeDamageBehaviour : MonoBehaviour
{
    [SerializeField] private float _maxHealth = 100f;
    [SerializeField] private float _health = 100f;
    [SerializeField] private bool _isPlayer;
    public event Action<float> OnTakeDamage;
    public event Action OnDeath;

    private void Awake()
    {
        if (_isPlayer)
        {
            _maxHealth *= PlayerStats.MaxHealthMultiplier;
        }

        _health = _maxHealth;
    }

    public void GetDamage(float damage)
    {
        if (_health <= 0f) return;

        _health -= damage;
        OnTakeDamage?.Invoke(_health);

        if (_health <= 0f)
        {
            OnDeath?.Invoke();
        }
    }
}