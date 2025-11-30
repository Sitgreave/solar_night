using System.Collections.Generic;
using DefaultNamespace.Upgrade;

public static class PlayerStats
{
    public static float MoveSpeed = 5.5f;
    public static List<EWeaponName> WeaponIds = new() { EWeaponName.RedPistol };
    public static int MaxHealth = 100;
    public static int WaveId = 0;
    public static float DamageMultiplier = 1.5f;
    public static float AttackSpeedMultiplier = 1.5f;
    public static float AttackDistanceMultiplier = 1.5f;
    public static int BulletsAmount = 2;
    public static int BulletThrought = 0;
    public static int Money = 100;
    public static float BulletSpeedMultiplier = 1;
    public static int LastDialogueId = 0;
    public static Dictionary<EUpgradeType, int> Upgrades = new Dictionary<EUpgradeType, int>();
    
    
}