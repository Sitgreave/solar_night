using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Serialization;

public abstract class WeaponBehaviour : MonoBehaviour
{
    [SerializeField] private float _interval = 0.3f; // задержка между атаками
    [SerializeField] private float _animationTime = 0; // подготовка к выстрелу (может быть 0)
    [SerializeField] private float _damage = 10f; // базовый урон
    [SerializeField] private float _impulseForce = 5f; // сила импульса
    [SerializeField] private Bullet _bulletPrefab;
    [SerializeField] private float _playerFollowSpeed = 10f;
    [SerializeField] private float _distanceFromPlayer = 1.2f;
    public float AngleOffset; 
    protected Bullet BulletPrefab => _bulletPrefab;
    private bool _isReloading;
    protected float Damage => _damage;
    protected float Impulse => _impulseForce;
    public float DistanceFromPlayer => _distanceFromPlayer;
    public float PlayerFollowSpeed => _playerFollowSpeed;
    protected abstract void Attack();

    private void Update()
    {
        if (Input.GetMouseButton(0) && !_isReloading)
        {
            PerformAttack().Forget();
        }
    }

    private async UniTaskVoid PerformAttack()
    {
        _isReloading = true;

        if (_animationTime > 0)
            await UniTask.Delay(TimeSpan.FromSeconds(_animationTime));

        Attack();

        // КД атаки
        await UniTask.Delay(TimeSpan.FromSeconds(_interval));

        _isReloading = false;
    }
}