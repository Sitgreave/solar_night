using System;
using Cysharp.Threading.Tasks;
using DefaultNamespace.Enemy;
using DefaultNamespace.Enemy.Attacks;
using Player;
using Player.WeaponCreation;
using UnityEngine;

public class EnemyAttackModule : MonoBehaviour
{
    private IAttackModule _attackModule;
    private EnemyStatsData _statsData;
    private PlayerEntity _playerEntity;
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private WeaponPrefabsBundle _weaponPrefabsBundle;
    [SerializeField] private Transform _gunPos;
    private WeaponBehaviour _weapon;

    private void AddWeapon(EWeaponName id)
    {
        var prefab = _weaponPrefabsBundle.GetBehaviour(id);
        _weapon = Instantiate(prefab, _gunPos);
    }

    public void Initialize(EnemyStatsData statsData, PlayerEntity playerEntity)
    {
        var attackType = statsData.AttackType;
        _statsData = statsData;
        _playerEntity = playerEntity;

        if (statsData.WeaponName != EWeaponName.None)
        {
            AddWeapon(statsData.WeaponName);
        }

        switch (attackType)
        {
            case EAttackType.Charge:
                _attackModule = new ChargeAttack(_rb, _statsData.ChargeSpeed, _statsData.AttackDelay);
                break;

            case EAttackType.Shot:
                _attackModule = new ShotAttack();
                break;

            case EAttackType.Aura:
                break;

            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    public async UniTask Attack()
    {
        await _attackModule.Attack(_statsData, _playerEntity, _weapon);
    }
}