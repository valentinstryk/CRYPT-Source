using System;
using TMPro;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public abstract class PickUp : MonoBehaviour
    {
        private Camera _playerCamera;
        [SerializeField] protected int bonusValue;
        [SerializeField] protected int cost;
        [SerializeField] protected TextMeshPro costText; 
        
        public int Cost => cost;
        public static Action<object, int> BonusApplied;

        public abstract void ApplyBonus();
    }
}