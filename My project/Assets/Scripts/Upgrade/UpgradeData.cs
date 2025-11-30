using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DefaultNamespace.Upgrade
{
    [CreateAssetMenu(fileName = "UpgradeData", menuName = "Upgrade/UpgradeData")]
    public class UpgradeData : ScriptableObject
    {
        public static UpgradeData Instance { get; private set; }

        public static void Load()
        {
            if (Instance != null) return;

            Instance = Resources.Load<UpgradeData>("UpgradeData");
        }


        public List<UpgradeItem> Upgrades = new List<UpgradeItem>();

        // =========================================================
        //                     NEXT COST (правильный)
        // =========================================================
        public int GetNextCost(EUpgradeType type)
        {
            var item = Upgrades.FirstOrDefault(x => x.UpgradeType == type);
            if (item == null) return -1;

            int currentLevel = CurrentLevel(type);
            int nextLevel = currentLevel + 1;

            if (nextLevel >= item.Upgrades.Count)
                return -1;

            return item.Upgrades[nextLevel].Cost;
        }

        // =========================================================
        //                   ГЕТТЕР ФИНАЛЬНОГО ЗНАЧЕНИЯ
        // =========================================================
        public float GetValue(EUpgradeType type)
        {
            var item = Upgrades.FirstOrDefault(x => x.UpgradeType == type);
            if (item == null) return 0;

            int level = CurrentLevel(type);
            level = Mathf.Clamp(level, 0, item.Upgrades.Count - 1);
            return item.Upgrades[level].Amount;
        }

        public int CurrentLevel(EUpgradeType type)
        {
            return PlayerStats.Upgrades.GetValueOrDefault(type, 0);
        }

        // =========================================================
        //                        ПОКУПКА
        // =========================================================
        public bool BuyUpgrade(EUpgradeType type)
        {
            if (type == EUpgradeType.Random)
                return BuyRandomUpgrade();

            var item = Upgrades.FirstOrDefault(x => x.UpgradeType == type);
            if (item == null) return false;

            int currentLevel = CurrentLevel(type);
            int nextLevel = currentLevel + 1;

            // дальше уровней нет
            if (nextLevel >= item.Upgrades.Count)
                return false;

            int cost = item.Upgrades[nextLevel].Cost;

            if (PlayerStats.Money < cost)
                return false;

            PlayerStats.Money -= cost;
            PlayerStats.Upgrades[type] = nextLevel;
            return true;
        }

        // =========================================================
        //                РАНДОМНАЯ ПОКУПКА
        // =========================================================
        private bool BuyRandomUpgrade()
        {
            int randomCost = GetNextCost(EUpgradeType.Random);
            if (randomCost < 0) return false;
            if (PlayerStats.Money < randomCost) return false;

            // фильтруем только те, у кого есть nextLevel
            var candidates = Upgrades
                    .Where(x =>
                            x.UpgradeType != EUpgradeType.Random &&
                            CurrentLevel(x.UpgradeType) + 1 < x.Upgrades.Count
                    )
                    .Select(x => x.UpgradeType)
                    .ToList();

            if (candidates.Count == 0)
                return false;

            PlayerStats.Money -= randomCost;

            var chosenType =
                    candidates[UnityEngine.Random.Range(0, candidates.Count)];

            int lvl = CurrentLevel(chosenType);
            PlayerStats.Upgrades[chosenType] = lvl + 1;

            return true;
        }

        // =========================================================
        //                       NAME & DESC
        // =========================================================
        public string GetName(EUpgradeType type)
        {
            return Upgrades.FirstOrDefault(x => x.UpgradeType == type)?.Name
                   ?? type.ToString();
        }

        public string GetDescription(EUpgradeType type)
        {
            return Upgrades.FirstOrDefault(x => x.UpgradeType == type)?.Description
                   ?? "—";
        }
    }

    // =============================================================
    //                        DATA CLASSES
    // =============================================================
    [Serializable]
    public class UpgradeItem
    {
        public EUpgradeType UpgradeType;
        public List<UpgradeAndCost> Upgrades;
        public Sprite Icon;
        public string Name;
        public string Description;
    }

    [Serializable]
    public class UpgradeAndCost
    {
        public int Cost;
        public float Amount;
    }

    public enum EUpgradeType
    {
        None,
        Damage,
        Movespeed,
        HP,
        Bullets,
        Attackspeed,
        AttackRange,
        Random,
        Income,
    }
}