using UnityEngine;

namespace DungeonMaster.Scripts
{
    [CreateAssetMenu(fileName = "StatUp", menuName = "ScriptableObjects/StatUpgrader/StaminaUp")]
    public class StaminaUp : UpgradeSO
    {
        public override void Apply(PlayerController playerController)
        {
            Debug.Log("Stamina increased");
            playerController.Movement.staminaRegenerationSpeed += bonusValue;
        }
    }
}