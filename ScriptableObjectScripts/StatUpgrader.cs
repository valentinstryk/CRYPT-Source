using System;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    [CreateAssetMenu(fileName = "StatUpgrader", menuName = "ScriptableObjects/StatUpgrader")]
    public class StatUpgrader : UpgradeSO
    {
        public static event Action buttonClicked; 
        public enum Stats
        {
            health,
            stamina,
            magic
        }

        [System.Serializable]
        public class StatPrefab
        {
            public Stats stat;
            public GameObject prefab;
        }

        public Stats selectedStat;

        public override void Apply(PlayerController playerController)
        {
            switch (selectedStat)
            {
                case Stats.health:
                    playerController.Health._maxHp += 1;
                    buttonClicked?.Invoke();
                    break;
                case Stats.stamina:
                    playerController.Movement.staminaRegenerationSpeed += 0.3f;
                    buttonClicked?.Invoke();
                    break;
                case Stats.magic:
                    playerController.Magic.mana += 20;
                    buttonClicked?.Invoke();
                    break;
            }
        }
    }
}