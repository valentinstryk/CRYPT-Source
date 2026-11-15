using UnityEngine;

namespace DungeonMaster.Scripts
{
    [CreateAssetMenu(fileName = "New UpgradeSO", menuName = "ScriptableObjects/UpgradeSO")]
    public abstract class UpgradeSO : ScriptableObject
    {
        [SerializeField] protected string upgradeName;
        [SerializeField] protected Sprite upgradeIcon;
        [TextArea] [SerializeField] protected string upgradeDescription;
        
        public string UpgradeName => upgradeName;
        public Sprite UpgradeIcon => upgradeIcon;
        public string UpgradeDescription => upgradeDescription;

        public abstract void Apply(PlayerController playerController); 
    }
}