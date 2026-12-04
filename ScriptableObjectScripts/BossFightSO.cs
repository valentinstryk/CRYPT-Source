using System.Collections;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    [CreateAssetMenu(fileName = "BossSO", menuName = "ScriptableObjects/Boss")]
    public class BossFightSO : ScriptableObject
    {
        [SerializeField] private float rangeAttackCooldown;
        [SerializeField] private float splashAttackCooldown;
        [SerializeField] private float meleeAttackCooldown;




        public float Range => rangeAttackCooldown;
        public float Splash => splashAttackCooldown;
        public float Melee => meleeAttackCooldown;

    }
}