using DefaultNamespace.Enemy;
using UnityEngine;

public class SimpleAIFollower : MonoBehaviour
{
    public Transform Target;
    public float MoveSpeed = 2f;
    [Header("Distances")] public float FollowRange = 6f; // до какого расстояния преследовать
    public float StopDistance = 1.2f; // на какой дистанции остановиться
    [Header("Avoidance")] public float AvoidRadius = 0.7f; // мягкое отталкивание
    public float AvoidStrength = 0.5f; // сила коррекции
    public LayerMask AllyMask;
    private AIInputProvider _input;
    private static readonly Collider2D[] _buffer = new Collider2D[8];
    [SerializeField] private EnemyEntity _enemyEntity;

    private void Awake()
    {
        _input = GetComponent<AIInputProvider>();
    }

    public void Initialize(Transform target, float stopDistance)
    {
        Target = target;
        StopDistance = stopDistance;
    }

    private void Update()
    {
        if (Target == null)
        {
            _input.TargetPoint = Vector2.negativeInfinity;
            return;
        }

        var selfPos = (Vector2)transform.position;
        var targetPos = (Vector2)Target.position;
        var dist = Vector2.Distance(selfPos, targetPos);

        // --- БЛИЗКО — стоим
        if (dist <= StopDistance)
        {
            _input.TargetPoint = transform.position;
            return;
        }

        // --- Добавляем мягкий avoidance ---
        var avoid = ComputeAvoidance();

        // точка, куда хотим идти (коррекция позиции)
        var finalTarget = targetPos + avoid;

        _input.TargetPoint = finalTarget;

        // собственно движение
        var dir = _input.GetMoveDirection();
        transform.position += (Vector3)(dir * (MoveSpeed * Time.deltaTime));
    }

    private Vector2 ComputeAvoidance()
    {
        var count = Physics2D.OverlapCircleNonAlloc(transform.position, AvoidRadius, _buffer, AllyMask);

        if (count == 0) return Vector2.zero;

        var result = Vector2.zero;
        Vector2 self = transform.position;

        for (var i = 0; i < count; i++)
        {
            if (_buffer[i].transform == transform) continue;

            var toOther = (Vector2)_buffer[i].transform.position - self;

            var d = toOther.magnitude;
            if (d < 0.001f) continue;

            // Чем ближе — тем сильнее отталкивание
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