using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace DefaultNamespace.Enemy
{
    [Serializable]
    public class EnemyStatsData
    {
        public EMobNames Id;
        public float Speed;
        public float AttackDamage;
        public Sprite Sprite;
        public float Health;
        public float ContactDamage;
        public float AttackDelay;
        public float AttackRange;
        public EAttackType AttackType;
    }

    [Serializable]
    public class EnemyWaveMetaData
    {
        public EMobNames EnemyId;
        public int Weight;
        public int CountLimit = -1;
    }

    public enum EMobNames
    {
        Looser,
        Chmonyam,
        Zhirniy,
        Stinky,
        Shitty,
    }

    public enum EAttackType
    {
        Charge,
        Shot,
        Aura,
    }
}