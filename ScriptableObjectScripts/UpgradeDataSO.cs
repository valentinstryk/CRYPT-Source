using System.Collections.Generic;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    [CreateAssetMenu(fileName = "New UpgradeDataSO", menuName = "ScriptableObjects/UpgradeDataSO")]
    public class UpgradeDataSO : ScriptableObject
    {
        public List<UpgradeSO> allUpgrades;
    }
}