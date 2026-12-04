using System;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    [CreateAssetMenu(fileName = "StatUp", menuName = "ScriptableObjects/StatUpgrader/HealthUp")]
    public class HealthUp : UpgradeSO
    {
        public static event Action<int> PlayerMaxHealthIncreased;
        public override void Apply(PlayerController playerController)
        {
            Debug.Log("MaxHp Increased");
            PlayerMaxHealthIncreased?.Invoke((int)bonusValue);
        }

    }
}