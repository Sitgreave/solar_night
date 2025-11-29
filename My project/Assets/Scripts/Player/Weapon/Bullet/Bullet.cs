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
    private int _damage;
    private CustomObjectPool<Bullet> _pool;
    private CancellationTokenSource _cts;
    private bool _isDead;
    private Vector3 _originalScale;
    [SerializeField] private Collider2D _collider;

    private void Awake()
    {
        _originalScale = transform.localScale;
    }

    public void Init(CustomObjectPool<Bullet> pool)
    {
        _pool = pool;

        // Сбрасываем состояние
        _isDead = false;
        _speed = 0;
        _dir = Vector2.zero;

        transform.localScale = _originalScale;

        _collider.enabled = true;

        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;

        gameObject.SetActive(false);
    }

    public void Fire(Vector2 direction, Vector2 pos, float speed, float lifeTime, int damage)
    {
        transform.position = pos;
        _dir = direction.normalized;
        _speed = speed;
        _lifeTime = lifeTime;
        _damage = damage;

        _isDead = false;
        _collider.enabled = true;

        _cts?.Cancel();
        _cts = new CancellationTokenSource();

        gameObject.SetActive(true);

        MoveLoop(_cts.Token).Forget();
    }

    // ---------------- MOVEMENT ----------------
    private async UniTaskVoid MoveLoop(CancellationToken token)
    {
        float t = 0;

        try
        {
            while (t < _lifeTime && !_isDead)
            {
                if (token.IsCancellationRequested)
                    break;

                transform.position += (Vector3)(_dir * (_speed * Time.deltaTime));
                t += Time.deltaTime;

                await UniTask.Yield(token);
            }
        }
        catch (OperationCanceledException)
        {
        }

        if (!_isDead)
            Despawn();
    }

    // ---------------- HIT LOGIC ----------------
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_isDead) return;

        if (other.CompareTag("Enemy"))
        {
            var takeDamage = other.GetComponent<TakeDamageBehaviour>();

            if (takeDamage == null) return;
            var hitDirection = other.transform.position - transform.position;
            takeDamage.GetDamage(_damage, hitDirection);
            HitAndDespawn().Forget();
        }
    }

    // ---------------- DEATH LOGIC ----------------
    private async UniTaskVoid HitAndDespawn()
    {
        if (_isDead) return;

        _isDead = true;

        // Отключаем движение мгновенно
        _speed = .01f;
        _collider.enabled = false;
        _cts?.Cancel();

        try
        {
            // Анимация разрушения (если объект уже не выключен)
            if (gameObject.activeInHierarchy)
                await transform.DOScale(0.2f, 0.15f).AsyncWaitForCompletion();
        }
        catch
        {
        }

        Despawn();
    }

    private void Despawn()
    {
        if (!gameObject.activeSelf) return;

        // Перестраховка
        _cts?.Cancel();

        gameObject.SetActive(false);
        _pool.Return(this);
    }
    
    private void OnDisable()
    {
        _cts?.Cancel();
    }

    private void OnDestroy()
    {
        _cts?.Cancel();
    }
}