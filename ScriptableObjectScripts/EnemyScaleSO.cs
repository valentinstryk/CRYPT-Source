using UnityEngine;

namespace DungeonMaster.Scripts
{
    [CreateAssetMenu(fileName = "EnemyScaleSO", menuName = "ScriptableObjects/EnemyScaleSO")]
    public class EnemyScaleSO : ScriptableObject
    {
        // [SerializeField] private float attackSpeedScale;
        // [SerializeField] private float movementSpeedScale;
        //[SerializeField] private float projectileSpeedScale;
        //SerializeField] private float dashDistanceScale;
        [SerializeField] private int maxMovementSpeedStacks;
        [SerializeField] private int maxAttackSpeedStacks;
        [SerializeField] private int maxProjectileSpeedStacks;
        [SerializeField] private int maxDashDistanceScale;
        [SerializeField] private float attackCooldownScale;


//        public float AttackScale => attackSpeedScale;
        //     public float MovementScale => movementSpeedScale;
        //  public float ProjectileSpeedScale => projectileSpeedScale;

//        public float DashDistanceScale => dashDistanceScale;
        public int MaxMovementScale => maxMovementSpeedStacks;
        public int MaxProjectileScale => maxProjectileSpeedStacks;
        public int MaxAttackScale => maxAttackSpeedStacks;

        public int MaxDashDistanceScale => maxDashDistanceScale;
        public float AttackCooldownScale => attackCooldownScale;
    }
}