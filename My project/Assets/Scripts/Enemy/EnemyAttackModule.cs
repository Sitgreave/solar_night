using System;
using Cysharp.Threading.Tasks;
using DefaultNamespace.Enemy;
using DefaultNamespace.Enemy.Attacks;
using Player;
using UnityEngine;

public class EnemyAttackModule : MonoBehaviour
{
    private IAttackModule _attackModule;
    private EnemyStatsData _statsData;
    private PlayerEntity _playerEntity;

    public void Initialize(EnemyStatsData statsData, PlayerEntity playerEntity)
    {
        var attackType = statsData.AttackType;
        _statsData = statsData;
        _playerEntity = playerEntity;

        switch (attackType)
        {
            case EAttackType.Charge:
                _attackModule = new ChargeAttack();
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
        await _attackModule.Attack(_statsData);
    }
}