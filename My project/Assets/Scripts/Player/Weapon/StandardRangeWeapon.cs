using DefaultNamespace.Upgrade;
using UnityEngine;
using DG.Tweening;

public class StandardRangeWeapon : WeaponBehaviour
{
    [SerializeField] AudioBankPlayer AudioPlayer;
    [Header("Recoil Settings")] [SerializeField]
    private bool _enablePositionRecoil = true;
    [SerializeField] private float _recoilDistance = 0.05f;
    [SerializeField] private float _recoilDuration = 0.08f;
    [SerializeField] private bool _enableScaleRecoil = false;
    [SerializeField] private float _scalePunch = 0.1f;
    [SerializeField] private float _scaleDuration = 0.08f;
    [Header("Bullet Settings")] [SerializeField]
    private int _precreateBulletCount = 100;
    [SerializeField] private float _lifeTime = 2f;
    [SerializeField] private ESide _orientation = ESide.Right;
    [SerializeField] private Transform _outputPoint;
    private CustomObjectPool<Bullet> _pool;
    private Tween _posTween;
    private Vector3 _originalLocalPos;
    private Tween _scaleTween;
    private Vector3 _baseLocalPos;
    private Vector3 _baseLocalScale;

    private void Awake()
    {
        _baseLocalPos = transform.localPosition;
        _baseLocalScale = transform.localScale;

        _pool = new CustomObjectPool<Bullet>(
                BulletPrefab,
                GlobalTrash.Instance.Transform,
                _precreateBulletCount
        );
        _originalLocalPos = transform.localPosition;
        _baseLocalPos = _originalLocalPos;

        foreach (var b in _pool.Active)
            b.Init(_pool, ControlledByPlayer);
    }

    protected override void Attack()
    {
        PlayRecoil();
        AudioPlayer.Play(EBankTypes.PistolShot);


        var bulletCount = 1;
        var through = 0;

        if (ControlledByPlayer)
        {
            bulletCount = Mathf.Max(1, (int)UpgradeData.Instance.GetValue(EUpgradeType.Bullets));
            through = Mathf.Max(0, PlayerStats.BulletThrought);
        }


        // направление "вперёд"
        Vector2 baseDir = _orientation == ESide.Left
                ? _outputPoint.right
                : -_outputPoint.right;

        // угол разброса
        var spreadAngle = 9f;
        var totalSpread = spreadAngle * (bulletCount - 1);
        var startAngle = -totalSpread * 0.5f;

        for (var i = 0; i < bulletCount; i++)
        {
            var bullet = _pool.Rent();
            bullet.Init(_pool, ControlledByPlayer);

            bullet.transform.position = _outputPoint.position;
            bullet.transform.rotation = transform.rotation;

            var angle = startAngle + i * spreadAngle;
            Vector2 dir = Quaternion.Euler(0, 0, angle) * baseDir;

            bullet.Fire(dir, _outputPoint.position, Impulse, _lifeTime, Damage, through);
        }
    }

    private void PlayRecoil()
    {
        if (_enablePositionRecoil)
        {
            _posTween?.Kill();

            // Всегда возвращаемся к ИСХОДНОЙ позиции
            transform.localPosition = _originalLocalPos;
            _baseLocalPos = _originalLocalPos;

            var dir = _orientation == ESide.Left ? 1f : -1f;
            var recoilLocal = new Vector3(dir * _recoilDistance, 0f, 0f);

            _posTween = transform
                    .DOLocalMove(_baseLocalPos + recoilLocal, _recoilDuration * 0.5f)
                    .SetEase(Ease.OutQuad)
                    .OnComplete(() =>
                    {
                        _posTween = transform
                                .DOLocalMove(_baseLocalPos, _recoilDuration * 0.5f)
                                .SetEase(Ease.InQuad);
                    });
        }

        if (!_enableScaleRecoil)
            return;

        _scaleTween?.Kill();
        transform.localScale = _baseLocalScale;

        var targetScale = _baseLocalScale * (1f - _scalePunch);

        _scaleTween = transform
                .DOScale(targetScale, _scaleDuration * 0.5f)
                .SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    _scaleTween = transform
                            .DOScale(_baseLocalScale, _scaleDuration * 0.5f)
                            .SetEase(Ease.InQuad);
                });
    }
}