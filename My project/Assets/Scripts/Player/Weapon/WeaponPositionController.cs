using System.Collections.Generic;
using Player.WeaponCreation;
using UnityEngine;

public class WeaponPositionController : MonoBehaviour
{
    private readonly List<WeaponBehaviour> _weapons = new();
    [SerializeField] private SpriteRenderer _playerSprite;
    private Transform _playerTransform;
    [SerializeField] private WeaponPrefabsBundle _prefabsBundle;
    private Camera _cam;

    public void Init(Transform playerTransform)
    {
        _playerTransform = playerTransform;
    }

    private void Awake()
    {
        _cam = Camera.main;
    }

    public void AddWeapon(EWeaponName id)
    {
        var prefab = _prefabsBundle.GetBehaviour(id);
        _weapons.Add(Instantiate(prefab, _playerTransform));
    }

    public void AddWeapon(List<EWeaponName> ids)
    {
        foreach (var id in ids)
        {
            AddWeapon(id);
        }
    }

    private void Update()
    {
        if (_playerTransform == null) return;

        var mouseWorld = _cam.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = _playerTransform.position.z;

        var dir = (mouseWorld - _playerTransform.position).normalized;
        var angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        // ------------------
        // PLAYER FLIP LOGIC
        // ------------------
        const float deadZone = 0.05f; // чтобы не дёргалось у центра

        _playerSprite.flipX = dir.x switch
        {
                > deadZone => true,
                < -deadZone => false,
                _ => _playerSprite.flipX
        };

        // ------------------
        // WEAPON FOLLOW LOGIC
        // ------------------
        foreach (var weapon in _weapons)
        {
            var distance = weapon.DistanceFromPlayer;
            var speed = weapon.PlayerFollowSpeed;

            var targetPos = _playerTransform.position + dir * distance;

            weapon.transform.position = Vector3.Lerp(
                    weapon.transform.position,
                    targetPos,
                    Time.deltaTime * speed
            );

            var finalAngle = angle + weapon.AngleOffset;
            weapon.transform.rotation = Quaternion.Euler(0, 0, finalAngle);
        }
    }
}