using System.Collections.Generic;
using DefaultNamespace.Upgrade;

public static class PlayerStats
{
    public static List<EWeaponName> WeaponIds = new() { EWeaponName.RedPistol };
    public static int WaveId = 0;
    public static int BulletThrought = 0;
    public static int Money = 100;
    public static int LastDialogueId = 0;
    public static Dictionary<EUpgradeType, int> Upgrades = new Dictionary<EUpgradeType, int>();
}