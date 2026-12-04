using System;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    [CreateAssetMenu(fileName = "EchoSO", menuName = "ScriptableObjects/BehaviourSO/EchoSO")]
    public class EchoSO : UpgradeSO
    {
        public static event Action EnableEcho;

        public override void Apply(PlayerController playerController)
        {
            EnableEcho?.Invoke();
        }
    }
}