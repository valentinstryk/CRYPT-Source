using UnityEngine;

namespace DungeonMaster.Scripts
{
    [CreateAssetMenu(fileName = "NewWeapon", menuName = "DungeonMaster/Weapon")]
    public class WeaponData : ScriptableObject
    {
        [Header("Shop")]
        public string displayName;
        public string itemDescription;
        public int cost;

        [Header("Fight")]
        public float fireRate;
        public int damage;
        public bool piercing;
        public int critChance;
        public int critMult;

        [Header("Prefab")]
        public Gun prefab;
    }
}