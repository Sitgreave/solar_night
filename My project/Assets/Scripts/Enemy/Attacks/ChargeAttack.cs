using Cysharp.Threading.Tasks;
using DefaultNamespace.Enemy;
using DefaultNamespace.Enemy.Attacks;
using Player;
using UnityEngine;

public class ChargeAttack : IAttackModule
{
    private readonly Rigidbody2D _rb;

    public ChargeAttack(Rigidbody2D rb)
    {
        _rb = rb;
    }

    public async UniTask Attack(
            EnemyStatsData stats,
            PlayerEntity target,
            WeaponBehaviour weaponBehaviour = null)
    {
        // задержка
        if (stats.AttackDelay > 0)
            await UniTask.Delay((int)(stats.AttackDelay * 1000));

        // направление 
        var dir = ((Vector2)target.transform.position - _rb.position).normalized;

        // толчок
        _rb.linearVelocity = dir * stats.ChargeSpeed;
        await UniTask.Delay((int)(stats.ChargeTime * 1000));
        if(_rb == null) return;
        _rb.linearVelocity = Vector2.zero;

        // длительность рывка
        await UniTask.Delay((int)( 1000));
    }
}