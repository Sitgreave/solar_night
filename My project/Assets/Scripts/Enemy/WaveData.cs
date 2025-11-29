using System;
using System.Collections.Generic;

namespace DefaultNamespace.Enemy
{
    [Serializable]
    public class WaveData
    {
        public List<EnemyWaveMetaData> Enemies;
        public int EnemiesCount;
        public float WavePowerMultiplier = 1;
        public int StageDelay = 5;
        public int MobPerStage = 5;

    }
}