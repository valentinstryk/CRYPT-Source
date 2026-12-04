using System;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    [CreateAssetMenu(fileName = "EchoSO", menuName = "ScriptableObjects/BehaviourSO/EnergeticVampireSO")]
    public class EnergeticVampireSO : UpgradeSO
    {
        public static event Action EnableEnergeticVampire;
        public override void Apply(PlayerController playerController)
        {
            EnableEnergeticVampire?.Invoke();
        }
    }
}