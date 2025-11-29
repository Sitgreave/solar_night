using DefaultNamespace.Enemy;
using Player;
using UnityEngine;

public class MobSpawner : MonoBehaviour
{
    private CustomObjectPool<EnemyEntity> _enemyPool;
    [Header("Prefab")] [SerializeField] private EnemyEntity _prefab;
    [Header("Spawn Area")] [SerializeField]
    private Vector2 _areaSize = new Vector2(4f, 4f);
    // область относительно transform.position

    private void Start()
    {
        _enemyPool = new CustomObjectPool<EnemyEntity>(_prefab, GlobalTrash.Instance.Transform, 5);
    }

    public EnemyEntity Spawn(EnemyStatsData statsData, PlayerEntity playerEntity)
    {
        var newEnemy = _enemyPool.Rent();

        newEnemy.transform.parent = transform;
        newEnemy.transform.position = GetRandomPointInArea();
        newEnemy.Initialize(statsData, playerEntity);
        return newEnemy;
    }

    private Vector3 GetRandomPointInArea()
    {
        var half = _areaSize * 0.5f;

        var x = Random.Range(-half.x, half.x);
        var y = Random.Range(-half.y, half.y);

        return transform.position + new Vector3(x, y, 0);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0f, 1f, 0f, 0.25f);
        Gizmos.DrawCube(transform.position, new Vector3(_areaSize.x, _areaSize.y, 0.1f));

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, new Vector3(_areaSize.x, _areaSize.y, 0.1f));
    }
}