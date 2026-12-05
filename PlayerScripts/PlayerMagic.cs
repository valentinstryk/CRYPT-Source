using System;
using System.Collections;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class PlayerMagic : MonoBehaviour
    {
        public int Mana { get; private set; }
        [SerializeField] protected int maxMana = 100;

        protected virtual void Start()
        {
            Mana = maxMana;
            GameUIManager.Instance.UpdatePlayerMana(Mana);
        }


        private void RestoreMana(object sender, int value)
        {
            if (sender is ManaPickUp)
            {
                Mana += value;
                Mana = Mathf.Clamp(Mana, 0, maxMana);
                GameUIManager.Instance.UpdatePlayerMana(Mana);
            }
        }

        private void CalculateMana(SpellSO spell)
        {
            Mana -= spell.ManaCost;
            Mana = Mathf.Clamp(Mana, 0, maxMana);
            GameUIManager.Instance.UpdatePlayerMana(Mana);
        }

        private void UpdateMaxMana(int value)
        {
            maxMana += value;
        }

        private void IgnoreManaCalculation(SpellSO spell)
        {
            Mana += spell.ManaCost;
            Mana = Mathf.Clamp(Mana, 0, maxMana);
        }

        private void OnEnable()
        {
            ManaUp.PlayerMaxManaIncreased += UpdateMaxMana;
            SpellSO.SpellCasted += CalculateMana;
            SpellController.IgnoreManaCost += IgnoreManaCalculation;
            ManaPickUp.BonusApplied += RestoreMana;
        }

        private void OnDisable()
        {
            ManaUp.PlayerMaxManaIncreased -= UpdateMaxMana;
            SpellSO.SpellCasted -= CalculateMana;
            SpellController.IgnoreManaCost -= IgnoreManaCalculation;
            ManaPickUp.BonusApplied -= RestoreMana;
        }
    }
}