using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovementController : MonoBehaviour
{
    private Rigidbody2D _rb;
    private IInputProvider _input;
    [Header("Movement")] public float MoveSpeed = 5f;
    public float Acceleration = 12f;
    public float Deceleration = 16f;
    public Vector2 CurrentVelocity { get; private set; }
    public float Angle { get; private set; }
    public float SpeedPercent { get; private set; } // 0..1
    [SerializeField] private TakeDamageBehaviour _takeDamageBehaviour;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _input = GetComponent<IInputProvider>();
    }

    public void Initialize(float moveSpeed)
    {
        MoveSpeed = moveSpeed;
    }

    private void FixedUpdate()
    {
        var targetDir = _input.GetMoveDirection();
        if (targetDir == Vector2.negativeInfinity) return;

        var targetVelocity = targetDir * MoveSpeed;

        // --- Плавное ускорение и торможение ---
        if (targetDir.sqrMagnitude > 0.01f)
        {
            CurrentVelocity = Vector2.MoveTowards(
                    CurrentVelocity,
                    targetVelocity,
                    Acceleration * Time.fixedDeltaTime
            );
        }
        else
        {
            CurrentVelocity = Vector2.MoveTowards(
                    CurrentVelocity,
                    Vector2.zero,
                    Deceleration * Time.fixedDeltaTime
            );
        }

        // движение
        if (CurrentVelocity.sqrMagnitude > 0.0001f)
        {
            _rb.MovePosition(_rb.position + CurrentVelocity * Time.fixedDeltaTime);
            Angle = GetAnimAngle(CurrentVelocity);
        }
        else
        {
            Angle = 0;
        }

        // --- SpeedPercent: 0..1 ---
        SpeedPercent = CurrentVelocity.magnitude / MoveSpeed;
    }

    private static float GetAnimAngle(Vector2 vel)
    {
        var raw = Mathf.Atan2(vel.y, vel.x) * Mathf.Rad2Deg;
        var normalized = Mathf.InverseLerp(-135f, 135f, raw) * 100f;
        return normalized;
    }
}