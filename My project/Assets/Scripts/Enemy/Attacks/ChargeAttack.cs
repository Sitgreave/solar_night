using Cysharp.Threading.Tasks;
using DefaultNamespace.Enemy;
using DefaultNamespace.Enemy.Attacks;
using Player;
using UnityEngine;

public class ChargeAttack : IAttackModule
{
    private readonly float _chargeSpeed;
    private readonly float _chargeDuration;
    private readonly float _stopDistance;

    public async UniTask Attack(EnemyStatsData stats, PlayerEntity target, WeaponBehaviour weaponBehaviour = null)
    {
        var enemy = target.transform;
        Vector2 startPos = enemy.position;
        Vector2 targetPos = target.transform.position;

        var dir = (targetPos - startPos).normalized;

        var t = 0f;
        var hit = false;

        // подписка на событие детектора столкновений
        // var collisionDetector = enemy.GetComponent<OnChargeCollisionDetector>();
//
        // if (collisionDetector != null)
        // {
        //     collisionDetector.Hit += OnHit;
        // }

        void OnHit()
        {
            hit = true;
        }

        while (t < _chargeDuration && !hit)
        {
            enemy.position += (Vector3)(dir * (_chargeSpeed * Time.deltaTime));

            // достиг точки
            if (Vector2.Distance(enemy.position, targetPos) <= _stopDistance)
                break;

            t += Time.deltaTime;
            await UniTask.Yield();
        }

        //  // отписка
        //  if (collisionDetector != null)
        //  {
        //      collisionDetector.Hit -= OnHit;
        //  }

        // остановка
        // (ты можешь тут дернуть анимацию, звук или смену стейта)
    }
}