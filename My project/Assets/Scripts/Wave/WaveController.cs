using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using DefaultNamespace.Enemy;
using UnityEngine;

public class WaveController : MonoBehaviour
{
    [SerializeField] private WaveBundle _waveBundle;
    [SerializeField] private SpawnerController _spawnerController;
    private int _currentWave = 0;
    private int _enemiesLeft = 0;
    public event Action<int> WaveEnded;
    public event Action<int> WaveStarted;
    private Dictionary<EMobNames, int> MobWavesLimits;

    private void Start()
    {
        StartWave();
    }

    public void StartWave()
    {
        var waveId = PlayerStats.WaveId;
        var wave = _waveBundle.Get(waveId);
        _enemiesLeft = wave.Enemies.Count;
        MobWavesLimits = new Dictionary<EMobNames, int>();
        _currentWave = waveId;

        foreach (var enemy in wave.Enemies)
        {
            if (enemy.CountLimit > 0)
                MobWavesLimits.TryAdd(enemy.EnemyId, enemy.CountLimit);
        }

        WaveSpawning(wave);
    }

    private async UniTask WaveSpawning(WaveData wave)
    {
        var delay = wave.StageDelay;
        WaveStarted?.Invoke(_currentWave);
        var spawned = 0;

        while (spawned < wave.EnemiesCount)
        {
            await UniTask.WaitForSeconds(delay);

            for (var i = 0; i < wave.MobPerStage; i++)
            {
                // актуальный пул (у которых лимит не исчерпан)
                var endedTypes = (from amount in MobWavesLimits where amount.Value <= 0 select amount.Key).ToList();
                var actualPool = wave.Enemies.Where(x => !endedTypes.Contains(x.EnemyId)).ToList();
                if (actualPool.Count == 0) break;

                // сумма весов
                var sumWeight = actualPool.Sum(x => x.Weight);

                // рулетка
                var roll = UnityEngine.Random.Range(0f, sumWeight);
                var accum = 0f;

                EnemyWaveMetaData chosen = null;

                foreach (var enemy in actualPool)
                {
                    accum += enemy.Weight;

                    if (!(roll <= accum)) continue;

                    chosen = enemy;
                    break;
                }

                if (chosen == null)
                    chosen = actualPool[^1];

                var entity = await _spawnerController.Spawn(chosen.EnemyId);
                entity.TakeDamageBehaviour.OnDeath += OnMobDied;

                // уменьшаем лимит
                if (MobWavesLimits.ContainsKey(chosen.EnemyId))
                {
                    MobWavesLimits[chosen.EnemyId]--;
                }

                spawned++;
                if (spawned == wave.EnemiesCount) break;
            }
        }
    }

    private void OnMobDied()
    {
        _enemiesLeft--;

        if (_enemiesLeft == 0)
        {
            WaveEnded?.Invoke(_currentWave);
        }
    }
}