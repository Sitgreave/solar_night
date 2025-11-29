using DefaultNamespace.Enemy;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class SimpleAIFollower : MonoBehaviour
{
    public Transform Target; // основная цель (игрок)
    public float MoveSpeed = 2f;
    [Header("Distances")] public float FollowRange = 6f;
    public float StopDistance = 1.2f;
    [Header("Avoidance")] public float AvoidRadius = 0.7f;
    public float AvoidStrength = 0.5f;
    public LayerMask AllyMask;
    [SerializeField] private EnemyAttackModule _attackModule;
    [SerializeField] private EnemyEntity _enemyEntity;
    private AIInputProvider _input;
    private Rigidbody2D _rb;
    private static readonly Collider2D[] _buffer = new Collider2D[12];
    
    private bool _hasForcedTarget;
    private Vector2 _forcedTarget;
    
    private bool _locked;

    private void Awake()
    {
        _input = GetComponent<AIInputProvider>();
        _rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize(Transform target, float stopDistance)
    {
        Target = target;
        StopDistance = stopDistance;
    }
    

    private async void Update()
    {
        if (_locked) return; // freeze для attack lock

        if (Target == null && !_hasForcedTarget)
        {
            _input.TargetPoint = Vector2.negativeInfinity;
            return;
        }

        var selfPos = _rb.position;

        // ↓ выбираем цель: либо игрок, либо вручную заданная координата
        var targetPos =
                _hasForcedTarget
                        ? _forcedTarget
                        : (Vector2)Target.position;

        var dist = Vector2.Distance(selfPos, targetPos);

        // ---- STOP-DISTANCE ----
        if (dist <= StopDistance)
        {
            _input.TargetPoint = selfPos;

            // если бот дошёл до принудительной точки → сбрасываем цель
            if (_hasForcedTarget)
                _hasForcedTarget = false;

            // атака только в режиме follow
            if (!_hasForcedTarget && _attackModule != null)
            {
                _locked = true;
                //await _attackModule.Attack();
                _locked = false;
            }

            return;
        }

        // ---- AVOIDANCE ----
        var avoid = ComputeAvoidance();

        // итоговая точка направления
        var desiredPoint = targetPos + avoid;

        _input.TargetPoint = desiredPoint;

        // движение только через Rigidbody2D
        var dir = _input.GetMoveDirection();
        var newPos = selfPos + dir * (MoveSpeed * Time.deltaTime);
        _rb.MovePosition(newPos);
    }

    private Vector2 ComputeAvoidance()
    {
        var count = Physics2D.OverlapCircleNonAlloc(
                _rb.position,
                AvoidRadius,
                _buffer,
                AllyMask
        );

        if (count == 0) return Vector2.zero;

        var self = _rb.position;
        var result = Vector2.zero;

        for (var i = 0; i < count; i++)
        {
            var other = _buffer[i];
            if (other.transform == transform) continue;

            var toOther = (Vector2)other.transform.position - self;
            var d = toOther.magnitude;

            if (d < 0.001f) continue;

            var force = (AvoidRadius - d) / AvoidRadius;
            result -= toOther.normalized * force;
        }

        return result * AvoidStrength;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, FollowRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, StopDistance);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, AvoidRadius);
    }
}