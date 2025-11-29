using System;
using UnityEngine;

namespace DefaultNamespace.Enemy
{
    [Serializable]
    public class EnemyStatsData
    {
        public EMobNames Id;
        public float Speed;
        public int AttackDamage;
        public Sprite Sprite;
        public int Health;
        public int ContactDamage;
        public float AttackDelay;
        public float AttackRange;
        public EAttackType AttackType;
        public EWeaponName WeaponName;
        public float ChargeSpeed = 15;
        public float ChargeTime = 1.5f;
        public RuntimeAnimatorController AnimatorOverrideController;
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
        NoneSpecial,
    }
}