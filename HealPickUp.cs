using TMPro;

namespace DungeonMaster.Scripts
{
    public class HealPickUp : PickUp
    {
        void Awake()
        {
            costText = GetComponentInChildren<TextMeshPro>();
        }

        void Start()
        {
            costText.text = cost.ToString();
        }

        public override void ApplyBonus()
        {
            BonusApplied?.Invoke(this, bonusValue);
        }
    }
}