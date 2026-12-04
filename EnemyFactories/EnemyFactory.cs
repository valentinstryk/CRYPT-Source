using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace DungeonMaster.Scripts
{
    public abstract class EnemyFactory : MonoBehaviour
    {
        private IObjectPool<Enemy> _enemyPool;
        protected Enemy.InitParameters MyMultiplier;


        protected virtual void Awake()
        {
            MyMultiplier.MvSpeed = 1;
            MyMultiplier.AtSpeed = 1;
            MyMultiplier.PrjSpeed = 1;
            MyMultiplier.DashDistance = 1;
        }

        public virtual Enemy SpawnEnemy(Vector3 position)
        {
            Enemy enemy = _enemyPool.Get();
            enemy.Init(_enemyPool, position, MyMultiplier);
            return enemy;
        }

        void ReturnValues(Enemy.InitParameters parameters)
        {
            MyMultiplier = parameters;
        }

        public abstract void DestroyMobs();

        void OnEnable() => EnemyUpgrader.EnemyScale += ReturnValues;

        void OnDisable() => EnemyUpgrader.EnemyScale -= ReturnValues;
    }
}