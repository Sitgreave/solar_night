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

        foreach (var b in _pool.Active)
            b.Init(_pool);
    }

    protected override void Attack()
    {
        PlayRecoil();
        AudioPlayer.Play(EBankTypes.PistolShot);
        var bullet = _pool.Rent();

        bullet.transform.position = transform.position;
        bullet.transform.rotation = transform.rotation;

        bullet.Init(_pool);

        var side = _orientation == ESide.Left ? _outputPoint.right : -_outputPoint.right;
        bullet.Fire(side, _outputPoint.position, Impulse, _lifeTime, Damage);
    }

    private void PlayRecoil()
    {
        // POSITION RECOIL
        if (_enablePositionRecoil)
        {
            _posTween?.Kill();

            // Актуальная "базовая" локальная позиция прямо перед выстрелом
            _baseLocalPos = transform.localPosition;

            // Отдача по локальной оси X:
            // Right = ствол смотрит вправо → отдача в -X
            // Left  = ствол смотрит влево → отдача в +X
            float dir = _orientation == ESide.Left ? 1f : -1f;
            Vector3 recoilLocal = new Vector3(dir * _recoilDistance, 0f, 0f);

            transform.localPosition = _baseLocalPos;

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

        // SCALE RECOIL
        if (!_enableScaleRecoil) return;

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