using System;
using DefaultNamespace.Enemy;
using DefaultNamespace.Enemy.Attacks;
using UnityEngine;

public class EnemyAttackModule : MonoBehaviour
{
    private IAttackModule _attackModule;

    public void Initialize(EnemyStatsData statsData)
    {
        var attackType = statsData.AttackType;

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
}