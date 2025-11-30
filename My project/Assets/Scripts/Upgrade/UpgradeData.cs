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

        private void OnEnable()
        {
            Instance = this;
        }

        public int GetNextCost(EUpgradeType type)
        {
            var item = Upgrades.FirstOrDefault(x => x.UpgradeType == type);
            if (item == null) return -1;

            int currentLevel = CurrentLevel(type);
            int nextLevel = currentLevel + 1;

            // если в SO нет уровня выше — конец
            if (nextLevel >= item.Upgrades.Count)
                return -1;

            return item.Upgrades[nextLevel].Cost;
        }

        public List<UpgradeItem> Upgrades = new List<UpgradeItem>();

        // =========================================================
        //                  ГЕТТЕР ФИНАЛЬНОГО ЗНАЧЕНИЯ
        // =========================================================
        public float GetValue(EUpgradeType type)
        {
            var item = Upgrades.FirstOrDefault(x => x.UpgradeType == type);
            if (item == null) return 0;

            int level = CurrentLevel(type);
            level = Mathf.Clamp(level, 0, item.Upgrades.Count - 1);

            return item.Upgrades[level].Amount;
        }

        // =========================================================
        //                          COST
        // =========================================================
        public int GetCost(EUpgradeType type)
        {
            var item = Upgrades.FirstOrDefault(x => x.UpgradeType == type);
            if (item == null) return 0;

            var level = PlayerStats.Upgrades.GetValueOrDefault(type, 0);

            if (level >= item.Upgrades.Count)
                return 0;

            return item.Upgrades[level].Cost;
        }

        public int CurrentLevel(EUpgradeType type)
        {
            return PlayerStats.Upgrades.GetValueOrDefault(type, 0);
        }

        public string GetName(EUpgradeType type)
        {
            return Upgrades.FirstOrDefault(x => x.UpgradeType == type)?.Name ?? type.ToString();
        }

        public string GetDescription(EUpgradeType type)
        {
            return Upgrades.FirstOrDefault(x => x.UpgradeType == type)?.Description ?? "—";
        }

        // =========================================================
        //                        ПОКУПКА
        // =========================================================
        public bool BuyUpgrade(EUpgradeType type)
        {
            var item = Upgrades.FirstOrDefault(x => x.UpgradeType == type);
            if (item == null) return false;

            int currentLevel = CurrentLevel(type);
            int nextLevel = currentLevel + 1;

            // нет следующих уровней
            if (nextLevel >= item.Upgrades.Count)
                return false;

            int cost = item.Upgrades[nextLevel].Cost;

            if (PlayerStats.Money < cost)
                return false;

            PlayerStats.Money -= cost;

            // поднимаем уровень
            PlayerStats.Upgrades[type] = nextLevel;

            return true;
        }

        // =========================================================
        //          РАНДОМ: ВЫБОР ОДНОГО ИЗ ДОСТУПНЫХ АПГРЕЙДОВ
        // =========================================================
        private bool BuyRandomUpgrade()
        {
            // список реальных апгрейдов
            var candidates = Upgrades
                    .Where(x => x.UpgradeType != EUpgradeType.Random)
                    .Where(x => CurrentLevel(x.UpgradeType) < x.Upgrades.Count)
                    .Select(x => x.UpgradeType)
                    .ToList();

            if (candidates.Count == 0)
                return false;

            var cost = GetCost(EUpgradeType.Random);

            if (PlayerStats.Money < cost)
                return false;

            PlayerStats.Money -= cost;

            // выбираем случайный апгрейд
            var randomType = candidates[UnityEngine.Random.Range(0, candidates.Count)];

            var current = CurrentLevel(randomType);
            PlayerStats.Upgrades[randomType] = current + 1;

            return true;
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
        public float Amount; // итоговое значение на этом уровне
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