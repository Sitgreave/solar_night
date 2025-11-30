using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Serialization;

public abstract class WeaponBehaviour : MonoBehaviour
{
    [SerializeField] private float _interval = 0.3f; // задержка между атаками
    [SerializeField] private float _animationTime = 0; // подготовка к выстрелу (может быть 0)
    [SerializeField] private int _damage = 10; // базовый урон
    [SerializeField] private float _impulseForce = 5f; // сила импульса
    [SerializeField] private Bullet _bulletPrefab;
    [SerializeField] private float _playerFollowSpeed = 10f;
    [SerializeField] private float _distanceFromPlayer = 1.2f;
    [FormerlySerializedAs("_controlledByPlayer")] [SerializeField] protected bool ControlledByPlayer;
    public float AngleOffset;
    protected Bullet BulletPrefab => _bulletPrefab;
    private bool _isReloading;
    protected int Damage => _damage;
    protected float Impulse => _impulseForce;
    public float DistanceFromPlayer => _distanceFromPlayer;
    public float PlayerFollowSpeed => _playerFollowSpeed;
    protected abstract void Attack();

    private void Awake()
    {
        if (!ControlledByPlayer) return;

        var damageMultiplied = _damage * PlayerStats.DamageMultiplier;
        _damage = (int)damageMultiplied;
        _interval /= PlayerStats.AttackSpeedMultiplier;
    }

    private void Update()
    {
        if (!ControlledByPlayer) return;

        if (Input.GetMouseButton(0) && !_isReloading)
        {
            PerformAttack().Forget();
        }
    }

    public async UniTask PerformAttack()
    {
        if (_isReloading) return;

        _isReloading = true;

        if (_animationTime > 0)
            await UniTask.Delay(TimeSpan.FromSeconds(_animationTime));
        if(gameObject == null) return;
        Attack();

        // КД атаки
        await UniTask.Delay(TimeSpan.FromSeconds(_interval));

        _isReloading = false;
    }
}