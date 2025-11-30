using System;
using System.Collections.Generic;
using System.Linq;
using DefaultNamespace.Upgrade;

public static class PlayerStats
{
    public static List<EWeaponName> WeaponIds = new() { EWeaponName.RedPistol };
    public static int WaveId = 0;
    public static int BulletThrought = 0;
    public static int Money = 5;
    public static int MaxHealth = 110;
    public static int LastDialogueId = 0;
    public static Dictionary<EUpgradeType, int> Upgrades =
            Enum.GetValues(typeof(EUpgradeType))
                    .Cast<EUpgradeType>()
                    .Where(t => t != EUpgradeType.None) // если надо исключить None
                    .ToDictionary(t => t, t => 0);
}