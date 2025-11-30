    using DefaultNamespace.Enemy;
    using UnityEngine;

    [RequireComponent(typeof(Rigidbody2D))]
    public class SimpleAIFollower : MonoBehaviour
    {
        public Transform Target;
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

        private async void FixedUpdate()
        {
            if (_locked)
            {
                _input.TargetPoint = _rb.position; // стоп
                return;
            }

            if (Target == null && !_hasForcedTarget)
            {
                _input.TargetPoint = Vector2.negativeInfinity;
                return;
            }

            var selfPos = _rb.position;

            Vector2 targetPos = _hasForcedTarget ? _forcedTarget : (Vector2)Target.position;

            var dist = Vector2.Distance(selfPos, targetPos);

            // STOP DISTANCE
            if (dist <= StopDistance)
            {
                _input.TargetPoint = selfPos;

                if (_hasForcedTarget)
                    _hasForcedTarget = false;

                if (!_hasForcedTarget && _attackModule != null)
                {
                    _locked = true;
                    _input.TargetPoint = Vector2.negativeInfinity;
                    await _attackModule.Attack();
                    _locked = false;
                }

                return;
            }

            // Avoidance
            var avoid = ComputeAvoidance();
            var desiredPoint = targetPos + avoid;

            // ВАЖНО: только ставим TargetPoint — не двигаем Rigidbody
            _input.TargetPoint = desiredPoint;
        }

        private Vector2 ComputeAvoidance()
        {
            var count = Physics2D.OverlapCircleNonAlloc(
                    _rb.position,
                    AvoidRadius,
                    _buffer,
                    AllyMask
            );

            if (count == 0)
                return Vector2.zero;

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
    }