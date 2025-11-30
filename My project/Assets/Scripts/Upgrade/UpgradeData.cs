using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DefaultNamespace.Upgrade
{
    [CreateAssetMenu(fileName = "UpgradeData", menuName = "Upgrade/UpgradeData")]
    public class UpgradeData : ScriptableObject
    {
        public List<UpgradeItem> Upgrades = new List<UpgradeItem>();

        public int GetCoastCost(EUpgradeType upgradeType)
        {
            var item = Upgrades.FirstOrDefault(x => x.UpgradeType == upgradeType);
            if (item == null) return 0;

            var level = CurrentUpgradeLevel(upgradeType);
            if (level >= item.Upgrades.Count) return 0;

            return item.Upgrades[level].Cost;
        }

        public int CurrentUpgradeLevel(EUpgradeType upgradeType)
        {
            var stats = PlayerStats.Upgrades;
            return stats.GetValueOrDefault(upgradeType, 0);
        }

        public int GetNextUpgradeAmount(EUpgradeType upgradeType)
        {
            var item = Upgrades.FirstOrDefault(x => x.UpgradeType == upgradeType);
            if (item == null) return 0;

            var level = CurrentUpgradeLevel(upgradeType);
            if (level >= item.Upgrades.Count) return 0;

            return item.Upgrades[level].Amount;
        }

        public string GetDescription(EUpgradeType upgradeType)
        {
            var item = Upgrades.FirstOrDefault(x => x.UpgradeType == upgradeType);
            return item?.Description ?? "—";
        }

        public string GetName(EUpgradeType upgradeType)
        {
            var item = Upgrades.FirstOrDefault(x => x.UpgradeType == upgradeType);
            return item?.Name ?? upgradeType.ToString();
        }

        // ======================================================================
        //                           ПОКУПКА АПГРЕЙДА
        // ======================================================================
        public bool BuyUpgrade(EUpgradeType upgradeType)
        {
            var item = Upgrades.FirstOrDefault(x => x.UpgradeType == upgradeType);
            if (item == null) return false;

            int level = CurrentUpgradeLevel(upgradeType);

            // Нет дальнейших уровней
            if (level >= item.Upgrades.Count)
                return false;

            var upgrade = item.Upgrades[level];
            int cost = upgrade.Cost;

            // Недостаточно денег
            if (PlayerStats.Money < cost)
                return false;

            // Снимаем деньги
            PlayerStats.Money -= cost;

            // Поднимаем уровень
            if (!PlayerStats.Upgrades.ContainsKey(upgradeType))
                PlayerStats.Upgrades[upgradeType] = 0;

            PlayerStats.Upgrades[upgradeType]++;

            // Применяем эффект
            ApplyUpgradeEffect(upgradeType, upgrade.Amount);

            return true;
        }

        // ======================================================================
        //                   ПРИМЕНЕНИЕ КОНКРЕТНЫХ ЭФФЕКТОВ
        // ======================================================================
        private void ApplyUpgradeEffect(EUpgradeType type, int amount)
        {
            switch (type)
            {
                case EUpgradeType.Movespeed:
                    PlayerStats.MoveSpeed += amount;
                    break;

                case EUpgradeType.Damage:
                    PlayerStats.DamageMultiplier += amount;
                    break;

                case EUpgradeType.Attackspeed:
                    PlayerStats.AttackSpeedMultiplier += amount;
                    break;

                case EUpgradeType.AttackRange:
                    PlayerStats.AttackDistanceMultiplier += amount;
                    break;

                case EUpgradeType.Bullets:
                    PlayerStats.BulletsAmount += amount;
                    break;

                case EUpgradeType.HP:
                    PlayerStats.MaxHealth += amount;
                    break;

                case EUpgradeType.Income:
                    // доход — процентный бонус
                    PlayerStats.Money += amount;
                    break;

                default:
                    Debug.LogWarning($"No effect handler for upgrade type: {type}");
                    break;
            }
        }
    }

    [Serializable]
    public class UpgradeItem
    {
        public EUpgradeType UpgradeType;
        public List<UpgradeAndCost> Upgrades;
        public Sprite Icon;
        public string Name;
        public string Description;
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

    [Serializable]
    public class UpgradeAndCost
    {
        public int Cost;
        public int Amount;
    }
}