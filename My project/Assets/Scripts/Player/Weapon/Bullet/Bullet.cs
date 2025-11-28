using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Vector2 _dir;
    private float _speed;
    private float _lifeTime;
    private float _damage;
    private CustomObjectPool<Bullet> _pool;
    private bool _isDisposed;
    private CancellationTokenSource _cts;

    public void Init(CustomObjectPool<Bullet> pool)
    {
        _pool = pool;
        _isDisposed = false;
    }

    public void Fire(Vector2 direction, float speed, float lifeTime, float damage)
    {
        _dir = direction.normalized;
        _speed = speed;
        _lifeTime = lifeTime;
        _damage = damage;

        _cts?.Cancel();
        _cts = new CancellationTokenSource();

        MoveLoop(_cts.Token).Forget();
    }

    private async UniTaskVoid MoveLoop(CancellationToken token)
    {
        var t = 0f;

        try
        {
            while (t < _lifeTime)
            {
                if (token.IsCancellationRequested)
                    break;

                // Bullet уничтожена → выходим немедленно
                if (this == null || gameObject == null)
                    return;

                transform.position += (Vector3)(_dir * (_speed * Time.deltaTime));
                t += Time.deltaTime;

                await UniTask.Yield(token);
            }
        }
        catch (OperationCanceledException)
        {
            // нормальная отмена
        }

        // если уничтожена — не возвращаем в пул
        if (this == null || gameObject == null)
            return;

        _pool.Return(this);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log(gameObject.name + " collided with " + other.gameObject.name);
        if (_isDisposed) return;

        if (other.CompareTag($"Enemy"))
        {
            var takeDamageBehaviour = other.gameObject.GetComponent<TakeDamageBehaviour>();
            takeDamageBehaviour.GetDamage(_damage);
            OnDispose();
            _pool.Return(this);
        }
        else if(other.CompareTag($"Player"))
        {
            
        }
    }

    public void OnDispose()
    {
        if (_isDisposed) return;

        _isDisposed = true;

        // Отключаем все таски
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
    }

    private void OnDisable()
    {
        // Если пул отключил объект — тоже остановим всё
        OnDispose();
    }

    private void OnDestroy()
    {
        // Если объект уничтожили – остановим задачи во избежание ошибок
        OnDispose();
    }
}