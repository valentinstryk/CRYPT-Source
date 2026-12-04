using System;
using System.Collections.Generic;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class Multipliers : MonoBehaviour
    {
        public static float increasedMovementSpeed = 1;
        public static float increasedAttackSpeed = 1;
        public static float increasedProjectileSpeed = 1;
        public static float increasedDashDistance = 1;
    }

    public class EnemyUpgrader : MonoBehaviour
    {
        [SerializeField] private EnemyScaleSO enemyScale;
        [SerializeField] private Transform[] enemyTypes;
        public Dictionary<string, int> upgradeCount = new();
        private int _bonusValue = 1;
        private int _currentValue = 1;

        public Enemy enemy;


        public static event Action<Enemy.InitParameters> EnemyScale;


        void Awake()
        {
            CreateUpgradeDictionary();
        }


        void CreateUpgradeDictionary()
        {
            upgradeCount.Add("AttackScale", _currentValue);
            upgradeCount.Add("MovementScale", _currentValue);
            upgradeCount.Add("ProjectileScale", _currentValue);
            upgradeCount.Add("DashDistance", _currentValue);
            Multipliers.increasedMovementSpeed = 1;
            Multipliers.increasedAttackSpeed = 1;
            Multipliers.increasedProjectileSpeed = 1;
            Multipliers.increasedDashDistance = 1;
        }


        void UpgradeCount(Vector3 none)
        {
            if (enemyScale.MaxMovementScale != upgradeCount["MovementScale"])
            {
                Multipliers.increasedMovementSpeed += 0.050f;
                upgradeCount["MovementScale"]++;
            }

            if (enemyScale.MaxAttackScale != upgradeCount["AttackScale"])
            {
                Multipliers.increasedAttackSpeed += 0.050f;
                upgradeCount["AttackScale"]++;
            }

            if (enemyScale.MaxProjectileScale != upgradeCount["ProjectileScale"])
            {
                Multipliers.increasedProjectileSpeed += 0.050f;
                upgradeCount["ProjectileScale"]++;
            }

            if (enemyScale.MaxDashDistanceScale != upgradeCount["DashDistance"])
            {
                Multipliers.increasedDashDistance += 0.050f;
                upgradeCount["DashDistance"]++;
            }

            Enemy.InitParameters parameters = new Enemy.InitParameters(Multipliers.increasedMovementSpeed,
                Multipliers.increasedAttackSpeed, Multipliers.increasedProjectileSpeed,
                Multipliers.increasedDashDistance);

            EnemyScale?.Invoke(parameters);
        }

        void OnEnable() => Boss.OnBossDeath += UpgradeCount;
        void OnDisable() => Boss.OnBossDeath -= UpgradeCount;
    }
}