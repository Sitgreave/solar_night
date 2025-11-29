using System.Collections.Generic;

public static class PlayerStats
{
    public static float MoveSpeed = 5.5f;
    // public static List<string> WeaponIds = new() { "Pistol", "BigPistol" };
    public static List<EWeaponName> WeaponIds = new() { EWeaponName.RedPistol };
    public static int MaxHealth = 100;
    public static int WaveId = 0;
}