using TMPro;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class ManaPickUp : PickUp
    {
        private void Awake()
        {
            costText = GetComponentInChildren<TextMeshPro>();
        }

        private void Start()
        {
            
            costText.text = cost.ToString();
        }

        public override void ApplyBonus()
        {
            BonusApplied?.Invoke(this, bonusValue);
        }

     
    }
}