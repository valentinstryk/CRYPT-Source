using UnityEngine;

namespace DungeonMaster.Scripts
{
    [CreateAssetMenu(fileName = "EnemyDescription", menuName = "ScriptableObjects/EnemyDescriptionSO")]
    public class EnemyDescription : ScriptableObject
    {
        [SerializeField] private int baseMaxHp;
        [SerializeField] private float baseSpeed;
        [SerializeField] private float baseMovementRange;
        [SerializeField] private float baseAggroRadius;
        [SerializeField] private int baseDamage;
        [SerializeField] private float baseAttackCooldown;
        [SerializeField] private float baseAttackSpeed;
        [SerializeField] private bool isBoss;
        [SerializeField] private int coinDropAmount;
        public int BaseMaxHp => baseMaxHp;
        public float BaseSpeed => baseSpeed;
        public float BaseMovementRange => baseMovementRange;
        public float BaseAggroRadius => baseAggroRadius;
        public int BaseDamage => baseDamage;
        public float BaseAttackCooldown => baseAttackCooldown;
        public float BaseAttackSpeed => baseAttackSpeed;

        public int CoinDropAmount => coinDropAmount;

        public bool IsBoss => isBoss;
    }
}