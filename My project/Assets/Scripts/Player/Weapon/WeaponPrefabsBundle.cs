using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Player.WeaponCreation
{
    [CreateAssetMenu(fileName = "Weapons", menuName = "Weapons", order = 1)]
    public class WeaponPrefabsBundle : ScriptableObject
    {
        public List<WeaponData> AllWeapons;

        public WeaponBehaviour GetBehaviour(string id)
        {
            return AllWeapons.First(x => x.Id == id).Prefab;
        }

        public List<WeaponBehaviour> GetBehaviours(List<string> id)
        {
            return AllWeapons.Where(x => id.Contains(x.Id)).Select(x => x.Prefab).ToList();
        }
    }
}