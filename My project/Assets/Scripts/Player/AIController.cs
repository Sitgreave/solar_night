using UnityEngine;

public class AIController : MonoBehaviour
{
    public Transform Target;
    public float AttackRange = 1.2f;
    public float StopDistance = 0.7f;
    public float AvoidanceRadius = 0.8f;
    [Header("Weights")] public float TargetWeight = 1.6f; // усилено: важнее идти к игроку
    public float AvoidWeight = 0.35f; // слабее: только корректировка
    public LayerMask AllyMask;
    private AIInputProvider _input;
    private Rigidbody2D _rb;
    private static readonly Collider2D[] _buffer = new Collider2D[12];
    private ContactFilter2D _filter;

    private void Awake()
    {
        _input = GetComponent<AIInputProvider>();
        _rb = GetComponent<Rigidbody2D>();

        _filter = new ContactFilter2D()
        {
                layerMask = AllyMask,
                useLayerMask = true,
                useTriggers = false
        };
    }

    private void Update()
    {
        if (Target == null)
        {
            _input.TargetPoint = Vector2.negativeInfinity;
            return;
        }

        var pos = _rb.position;
        var targetPos = GetTargetPos();

        var dist = Vector2.Distance(pos, targetPos);

        // --- атака ---
        if (dist <= AttackRange)
        {
            _input.TargetPoint = Vector2.zero;
            return;
        }

        // --- движение к цели ---
        var toTarget = (targetPos - pos).normalized;

        // --- мягкое избегание ---
        var avoid = ComputeAvoidance(pos, toTarget);

        // --- финальный steering ---
        var final = toTarget * TargetWeight + avoid * AvoidWeight;

        if (dist < StopDistance)
            final = Vector2.zero;

        _input.TargetPoint = final.normalized;
    }

    private Vector2 GetTargetPos()
    {
        return Target.position;
    }

    private Vector2 ComputeAvoidance(Vector2 pos, Vector2 myDir)
    {
        var count = Physics2D.OverlapCircle(pos, AvoidanceRadius, _filter, _buffer);

        if (count == 0)
            return Vector2.zero;

        var push = Vector2.zero;

        for (var i = 0; i < count; i++)
        {
            var c = _buffer[i];
            if (!c) continue;
            if (c.attachedRigidbody == _rb) continue;

            var op = c.attachedRigidbody ? c.attachedRigidbody.position : (Vector2)c.transform.position;
            var away = pos - op;
            var d = away.magnitude;

            if (d < 0.01f)
                continue;

            // реагируем только на тех, кто ВПЕРЕДИ
            if (Vector2.Dot(myDir, away) < 0f)
                continue;

            // Чем ближе — тем сильнее отталкиваемся
            push += away.normalized * (1f / d);
        }

        return push; // НЕ нормализуем
    }
}