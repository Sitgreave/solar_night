using UnityEngine;

public class WeaponPositionController : MonoBehaviour
{
    [SerializeField] private Transform _playerTransform;
    [SerializeField] private Transform _weaponTransform;
    [SerializeField] private float _followSpeed = 10f;
    [SerializeField] private float _distance = 1.2f;
    private Camera _cam;

    private void Awake()
    {
        _cam = Camera.main;
    }

    private void Update()
    {
        var mouseWorld = _cam.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = _playerTransform.position.z;

        var dir = (mouseWorld - _playerTransform.position).normalized;

        // Точка, где должно находиться оружие
        var targetPos = _playerTransform.position + dir * _distance;

        _weaponTransform.position = Vector3.Lerp(
                _weaponTransform.position,
                targetPos,
                Time.deltaTime * _followSpeed
        );

        // Поворот оружия на мышь
        var angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        _weaponTransform.rotation = Quaternion.Euler(0, 0, angle);
    }
}