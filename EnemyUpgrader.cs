using System;
using System.Collections.Generic;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class EnemyUpgrader : MonoBehaviour
    {
        private float _increasedMovementSpeed = 1;
        private float _increasedAttackSpeed = 1;
        private float _increasedProjectileSpeed = 1;
        private float _increasedDashDistance = 1;

        [SerializeField] private EnemyScaleSO enemyScale;
        [SerializeField] private Transform[] enemyTypes;
        private Dictionary<string, int> upgradeCount = new();
        private const int CurrentValue = 1;

        public static event Action<Enemy.InitParameters> EnemyScale;


        private void Awake()
        {
            CreateUpgradeDictionary();
        }


        private void CreateUpgradeDictionary()
        {
            upgradeCount.Add("AttackScale", CurrentValue);
            upgradeCount.Add("MovementScale", CurrentValue);
            upgradeCount.Add("ProjectileScale", CurrentValue);
            upgradeCount.Add("DashDistance", CurrentValue);
        }


        private void UpgradeCount(Vector3 none)
        {
            if (enemyScale.MaxMovementScale != upgradeCount["MovementScale"])
            {
                _increasedMovementSpeed += 0.15f;
                upgradeCount["MovementScale"]++;
            }

            if (enemyScale.MaxAttackScale != upgradeCount["AttackScale"])
            {
                _increasedAttackSpeed += 0.15f;
                upgradeCount["AttackScale"]++;
            }

            if (enemyScale.MaxProjectileScale != upgradeCount["ProjectileScale"])
            {
                _increasedProjectileSpeed += 0.15f;
                upgradeCount["ProjectileScale"]++;
            }

            if (enemyScale.MaxDashDistanceScale != upgradeCount["DashDistance"])
            {
                _increasedDashDistance += 0.15f;
                upgradeCount["DashDistance"]++;
            }

            var parameters = new Enemy.InitParameters(_increasedMovementSpeed,
                _increasedAttackSpeed, _increasedProjectileSpeed,
                _increasedDashDistance);

            EnemyScale?.Invoke(parameters);
        }

        private void OnEnable() => Boss.OnBossDeath += UpgradeCount;
        private void OnDisable() => Boss.OnBossDeath -= UpgradeCount;
    }
}