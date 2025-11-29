using System.Collections.Generic;
using System.Linq;
using DefaultNamespace.Enemy;
using Player.WeaponCreation;
using UnityEngine;

public class SpawnerController : MonoBehaviour
{
    [SerializeField] private List<MobSpawner> _spawnPoints;
    [SerializeField] private EnemyBundle _enemyBundle;
    [SerializeField] private PlayerSpawner _playerSpawner;
  

    public EnemyEntity Spawn(EMobNames mobName)
    {
        _playerSpawner.TryGetPlayer(out var playerEntity);
        var playerPosition = playerEntity.playerMovement.transform.position;

        var farthestSpawner = _spawnPoints
                .OrderByDescending(sp => Vector3.SqrMagnitude(sp.transform.position - playerPosition))
                .First();

        var entity = farthestSpawner.Spawn(_enemyBundle.Get(mobName), playerEntity);
        entity.gameObject.name = mobName.ToString();
        return entity;
    }
}