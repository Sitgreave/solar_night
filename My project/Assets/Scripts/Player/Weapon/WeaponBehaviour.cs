using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DefaultNamespace.Upgrade;
using UnityEngine;
using UnityEngine.Serialization;

public abstract class WeaponBehaviour : MonoBehaviour
{
    [SerializeField] private float _interval = 0.3f;
    [SerializeField] private float _animationTime = 0;
    [SerializeField] private int _damage = 10;
    [SerializeField] private float _impulseForce = 5f;
    [SerializeField] private Bullet _bulletPrefab;
    [SerializeField] private float _playerFollowSpeed = 10f;
    [SerializeField] private float _distanceFromPlayer = 1.2f;
    [FormerlySerializedAs("_controlledByPlayer")] [SerializeField]
    protected bool ControlledByPlayer;
    public float AngleOffset;
    protected Bullet BulletPrefab => _bulletPrefab;
    protected int Damage => _damage;
    protected float Impulse => _impulseForce;
    public float DistanceFromPlayer => _distanceFromPlayer;
    public float PlayerFollowSpeed => _playerFollowSpeed;
    protected abstract void Attack();
    private bool _isReloading;
    private CancellationTokenSource _cts;

    private void Awake()
    {
        _cts = new CancellationTokenSource();

        if (!ControlledByPlayer) return;

        _damage = (int)(_damage * UpgradeData.Instance.GetValue(EUpgradeType.Damage));
        _interval /= UpgradeData.Instance.GetValue(EUpgradeType.Attackspeed);
    }

    private void Update()
    {
        if (!ControlledByPlayer) return;

        if (Input.GetMouseButton(0) && !_isReloading)
        {
            PerformAttack().Forget();
        }
    }

    public async UniTask PerformAttack()
    {
        if (_isReloading) return;


        try
        {
            _cts = new CancellationTokenSource();
            if (_animationTime > 0)
                await UniTask.Delay(TimeSpan.FromSeconds(_animationTime), cancellationToken: _cts.Token);

            if (this == null || _cts == null) return;

            Attack();
            _isReloading = true;
            await UniTask.Delay(TimeSpan.FromSeconds(_interval), cancellationToken: _cts.Token);

            if (this == null || _cts == null) return;
        }
        catch (OperationCanceledException)
        {
            _isReloading = false;
        }
        finally
        {
            _isReloading = false;
        }
    }

    private void OnDestroy()
    {
        _cts?.Cancel();
        _cts?.Dispose();
    }
}