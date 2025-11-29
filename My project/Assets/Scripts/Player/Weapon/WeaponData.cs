using System;

namespace Player.WeaponCreation
{
    [Serializable]
    public class WeaponData
    {
        public EWeaponName Id;
        public WeaponBehaviour Prefab;
    }
}