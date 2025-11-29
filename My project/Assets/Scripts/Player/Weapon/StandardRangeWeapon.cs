using UnityEngine;

public class StandardRangeWeapon : WeaponBehaviour
{
    [SerializeField] private int _precreateBulletCount = 100;
    [SerializeField] private float _lifeTime = 2f;
    [SerializeField] private ESide _orientation = ESide.Right;
    [SerializeField] private Transform _outputPoint;
    private CustomObjectPool<Bullet> _pool;

    private void Start()
    {
        _pool = new CustomObjectPool<Bullet>(
                BulletPrefab,
                GlobalTrash.Instance.Transform,
                _precreateBulletCount
        );

        foreach (var b in _pool.Active)
        {
            b.Init(_pool);
        }
    }

    protected override void Attack()
    {
        var bullet = _pool.Rent();

        bullet.transform.position = transform.position;
        bullet.transform.rotation = transform.rotation;

        bullet.Init(_pool);
        var side = _orientation == ESide.Left ? _outputPoint.right : -_outputPoint.right;
        bullet.Fire(side, _outputPoint.position, Impulse, _lifeTime, Damage);
    }
}