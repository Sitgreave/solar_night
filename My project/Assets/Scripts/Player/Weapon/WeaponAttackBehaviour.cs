using System;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using UnityEngine;

public abstract class WeaponAttackBehaviour : MonoBehaviour
{
    [SerializeField] private float _interval = 0.3f; // задержка между атаками
    [SerializeField] private float _animationTime = 0; // подготовка к выстрелу (может быть 0)
    [SerializeField] private float _damage = 10f; // базовый урон
    [SerializeField] private float _impulseForce = 5f; // сила импульса
    [SerializeField, CanBeNull] private GameObject _bulletPrefab;
    protected GameObject BulletPrefab => _bulletPrefab;
    
    private bool _isReloading;
    protected float Damage => _damage;
    protected float Impulse => _impulseForce;
    protected abstract void Attack();

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && !_isReloading)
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