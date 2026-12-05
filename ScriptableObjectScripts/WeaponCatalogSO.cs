using System.Collections;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    [CreateAssetMenu(fileName = "WeaponCatalog", menuName = "ScriptableObjects/WeaponCatalogSO")]
    public class WeaponCatalogSO : ScriptableObject, IEnumerable
    {
        public WeaponData[] allWeapons;
        public IEnumerator GetEnumerator()
        {
            throw new System.NotImplementedException();
        }
    }
}