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

    // Footstep audio
    [Header("Audio")]
    [SerializeField] private AudioBankPlayer _audioBankPlayer;
    [SerializeField] private ProceduralSoundBank _playerAudioBank;
    [Tooltip("Min interval between footsteps at max speed (seconds)")]
    [SerializeField] private float _minStepInterval = 0.18f;
    [Tooltip("Max interval between footsteps at min speed (seconds)")]
    [SerializeField] private float _maxStepInterval = 0.6f;
    private float _stepTimer = 0f;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _input = GetComponent<IInputProvider>();
        if (_audioBankPlayer == null)
            _audioBankPlayer = GetComponent<AudioBankPlayer>();
        // If a bank is assigned in inspector, set it to the player audio bank player
        if (_audioBankPlayer != null && _playerAudioBank != null)
        {
            _audioBankPlayer.SetBank(_playerAudioBank);
        }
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

        // Footstep handling: play PlayerFootstep while moving
        if (CurrentVelocity.sqrMagnitude > 0.0001f)
        {
            _stepTimer -= Time.fixedDeltaTime;
            if (_stepTimer <= 0f)
            {
                // compute next interval based on speed
                float interval = Mathf.Lerp(_maxStepInterval, _minStepInterval, Mathf.Clamp01(SpeedPercent));
                _stepTimer = interval;

                // play footstep sound if audio player assigned
                try
                {
                    _audioBankPlayer?.Play(EBankTypes.PlayerFootstep);
                }
                catch (System.Exception ex)
                {
                    Debug.LogWarning($"[MovementController] Error playing footstep: {ex.Message}");
                }
            }
        }
        else
        {
            // reset timer when stopped so steps play immediately when starting again
            _stepTimer = 0f;
        }
    }

    private static float GetAnimAngle(Vector2 vel)
    {
        var raw = Mathf.Atan2(vel.y, vel.x) * Mathf.Rad2Deg;
        var normalized = Mathf.InverseLerp(-135f, 135f, raw) * 100f;
        return normalized;
    }
}