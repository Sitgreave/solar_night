using UnityEngine;

public class EnemyWeaponAimController : MonoBehaviour
{
    [Header("Refs")] private Transform _enemyTransform;
    [SerializeField] private SpriteRenderer _enemySprite;
    [SerializeField] private Transform _weapon;
    private Transform _target;
    [Header("Settings")] [SerializeField] private float _weaponDistance = 0.9f;
    [SerializeField] private float _followSpeed = 8f;
    private const float _deadZone = 0.05f;
    [SerializeField] private float _angleOffset = 0f;

    public void Initialize(Transform target)
    {
        _enemyTransform = transform;
        _target = target;
    }

    private void LateUpdate()
    {
        if (_target == null || _enemyTransform == null)
            return;

        var selfPos = _enemyTransform.position;
        var targetPos = _target.position;

        // направление на игрока
        var dir = (targetPos - selfPos).normalized;

        // -------------------------
        // FLIP (как у WeaponPositionController)
        // -------------------------
        _enemySprite.flipX = dir.x switch
        {
                > _deadZone => true,
                < -_deadZone => false,
                _ => _enemySprite.flipX
        };

        // -------------------------
        // Оружие следует за игроком
        // -------------------------
        var idealWeaponPos = selfPos + (Vector3)(dir * _weaponDistance);

        _weapon.position = Vector3.Lerp(
                _weapon.position,
                idealWeaponPos,
                Time.deltaTime * _followSpeed
        );

        // -------------------------
        // Поворот оружия
        // -------------------------
        var angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        _weapon.rotation = Quaternion.Euler(
                0f,
                0f,
                angle + _angleOffset
        );
    }

    public void SetTarget(Transform target)
    {
        _target = target;
    }
}