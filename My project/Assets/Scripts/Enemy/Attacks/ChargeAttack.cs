using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DefaultNamespace.Enemy;
using DefaultNamespace.Enemy.Attacks;
using Player;
using UnityEngine;

public class ChargeAttack : IAttackModule, IDisposable
{
    private readonly Rigidbody2D _rb;
    private CancellationTokenSource _cts;

    public ChargeAttack(Rigidbody2D rb)
    {
        _rb = rb;
        _cts = new CancellationTokenSource();
    }

    public async UniTask Attack(
            EnemyStatsData stats,
            PlayerEntity target,
            WeaponBehaviour weaponBehaviour = null)
    {
        if (_cts.IsCancellationRequested) return;

        var token = _cts.Token;

        // задержка
        if (stats.AttackDelay > 0)
            await UniTask.Delay((int)(stats.AttackDelay * 1000), cancellationToken: token);

        if (_cts.IsCancellationRequested || _rb == null) return;

        // направление к цели
        var dir = ((Vector2)target.transform.position - _rb.position).normalized;

        // толчок
        _rb.linearVelocity = dir * stats.ChargeSpeed;

        await UniTask.Delay((int)(stats.ChargeTime * 1000), cancellationToken: token);

        if (_cts.IsCancellationRequested || _rb == null) return;

        _rb.linearVelocity = Vector2.zero;

        // пост-анимация
        await UniTask.Delay(1000, cancellationToken: token);
    }

    public void Dispose()
    {
        if (_cts == null) return;

        _cts.Cancel();
        _cts.Dispose();
        _cts = null;

        if (_rb != null)
            _rb.linearVelocity = Vector2.zero;
    }
}