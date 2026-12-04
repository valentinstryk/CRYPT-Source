using System;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    [CreateAssetMenu(fileName = "StatUp", menuName = "ScriptableObjects/StatUpgrader/ManaUp")]
    public class ManaUp : UpgradeSO
    {
        public static event Action<int> PlayerMaxManaIncreased;

        public override void Apply(PlayerController playerController)
        {
            Debug.Log("MaxMana Increased");

            PlayerMaxManaIncreased?.Invoke((int)bonusValue);
        }
    }
}