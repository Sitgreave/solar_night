using Cysharp.Threading.Tasks;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Vector2 _dir;
    private float _speed;
    private float _lifeTime;
    private float _damage;
    private CustomObjectPool<Bullet> _pool;

    public void Init(CustomObjectPool<Bullet> pool)
    {
        _pool = pool;
    }

    public void Fire(Vector2 direction, float speed, float lifeTime, float damage)
    {
        _dir = direction.normalized;
        _speed = speed;
        _lifeTime = lifeTime;
        _damage = damage;
        MoveLoop().Forget();
    }

    private async UniTaskVoid MoveLoop()
    {
        var t = 0f;

        while (t < _lifeTime)
        {
            transform.position += (Vector3)(_dir * (_speed * Time.deltaTime));
            t += Time.deltaTime;
            await UniTask.Yield();
        }

        _pool.Return(this);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // обработка попадания
        // например: other.GetComponent<Enemy>()?.Hit();
        _pool.Return(this);
    }
}