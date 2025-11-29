using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DefaultNamespace.Enemy
{
    [CreateAssetMenu(fileName = "EnemyBundle", menuName = "Enemies", order = 1)]
    public class EnemyBundle : ScriptableObject
    {
        public List<EnemyStatsData> Enemies;

        public EnemyStatsData Get(EMobNames id)
        {
            return Enemies.First(x => x.Id == id);
        }
    }
}