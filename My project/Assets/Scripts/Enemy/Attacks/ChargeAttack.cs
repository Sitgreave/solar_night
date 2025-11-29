using Cysharp.Threading.Tasks;
using DefaultNamespace.Enemy;
using DefaultNamespace.Enemy.Attacks;
using Player;
using UnityEngine;

public class ChargeAttack : IAttackModule
{
    private readonly float _chargeSpeed;
    private readonly float _chargeDuration;
    private readonly Rigidbody2D _rb;

    public ChargeAttack(Rigidbody2D rb, float chargeSpeed, float chargeDuration)
    {
        _rb = rb;
        _chargeSpeed = chargeSpeed;
        _chargeDuration = chargeDuration;
    }

    public async UniTask Attack(EnemyStatsData stats, PlayerEntity target, WeaponBehaviour weaponBehaviour = null)
    {
        var delay = stats.AttackDelay;
        var maxDistance = stats.AttackRange;

        // --- КАСТ / ПОДГОТОВКА ---
        if (delay > 0f)
            await UniTask.Delay((int)(delay * 1000));

        // --- ФИКСАЦИЯ НАПРАВЛЕНИЯ ---
        var startPos = _rb.position;
        Vector2 targetPoint = target.transform.position;
        var dir = (targetPoint - startPos).normalized;

        var t = 0f;

        // --- РЫВОК ---
        while (t < _chargeDuration)
        {
            var nextPos = _rb.position + dir * (_chargeSpeed * Time.deltaTime);

            // Прерываем, если вышли за пределы range
            if (Vector2.Distance(startPos, nextPos) >= maxDistance)
                break;

            _rb.MovePosition(nextPos);

            t += Time.deltaTime;
            await UniTask.Yield(PlayerLoopTiming.FixedUpdate);
        }

        // Остановка
        _rb.velocity = Vector2.zero;
    }
}