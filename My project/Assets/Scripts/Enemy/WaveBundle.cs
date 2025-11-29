using System.Collections.Generic;
using UnityEngine;

namespace DefaultNamespace.Enemy
{
    [CreateAssetMenu(fileName = "EnemyWave", menuName = "Enemy", order = 1)]
    public class WaveBundle : ScriptableObject
    {
        public List<WaveData> Waves;

        public WaveData Get(int index)
        {
            return Waves[index];
        }
    }
}