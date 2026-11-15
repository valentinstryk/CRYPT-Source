using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace DungeonMaster.Scripts
{
    public abstract class EnemyFactory : MonoBehaviour
    {
        private IObjectPool<Enemy> _enemyPool;
        public static EnemyFactory Instance;


        void Awake()
        {
            Instance = this;
        }

        public virtual Enemy SpawnEnemy(Vector3 position)
        {
            Enemy enemy = _enemyPool.Get();
            enemy.Init(_enemyPool, position);
            return enemy;
        }

        public abstract void DestroyMobs();
    }
}