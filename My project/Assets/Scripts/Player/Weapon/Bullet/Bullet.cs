using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using DG.Tweening;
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
    private Vector2 _scale;

    private void Awake()
    {
        _scale = transform.localScale;
    }

    public void Init(CustomObjectPool<Bullet> pool)
    {
        gameObject.SetActive(false);
        _pool = pool;
        _speed = 0;
        _dir = Vector2.zero;
        transform.localScale = _scale;
        _isDisposed = false;
    }

    public void Fire(Vector2 direction, Vector2 pos, float speed, float lifeTime, float damage)
    {
        transform.position = pos;
        _dir = direction.normalized;
        _speed = speed;
        _lifeTime = lifeTime;
        _damage = damage;

        _cts?.Cancel();
        _cts = new CancellationTokenSource();
        gameObject.SetActive(true);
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

    private async void OnTriggerEnter2D(Collider2D other)
    {
        if (_isDisposed) return;

        if (other.CompareTag($"Enemy"))
        {
            var takeDamageBehaviour = other.gameObject.GetComponent<TakeDamageBehaviour>();
            takeDamageBehaviour.GetDamage(_damage);
            _speed *= .05f;
            await AnimatedDestroy();
            OnDispose();
            _pool.Return(this);
        }
        else if (other.CompareTag($"Player"))
        {
        }
    }

    private async UniTask AnimatedDestroy()
    {
        await transform.DOScale(.2f, .2f).AsyncWaitForCompletion();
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