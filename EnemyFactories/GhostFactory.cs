using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace DungeonMaster.Scripts
{
    public class GhostFactory : EnemyFactory
    {
        private IObjectPool<Enemy> _ghostPool;

        [SerializeField] private int defaultCapacity;
        [SerializeField] private int maxSize;
        [SerializeField] private bool collectionCheck;
        [SerializeField] private List<Enemy> activeGhosts;
        public Ghost ghost;

        protected override void Awake()
        {
            base.Awake();
            _ghostPool = new ObjectPool<Enemy>(
                createFunc: () => Instantiate(ghost, transform),
                actionOnGet: (enemyGhost) =>
                {
                    enemyGhost.gameObject.SetActive(true);
                    activeGhosts.Add(enemyGhost);
                },
                actionOnRelease: (enemyGhost) =>
                {
                    activeGhosts.Remove(enemyGhost);
                    enemyGhost.gameObject.SetActive(false);
                },
                actionOnDestroy: (enemyGhost) => Destroy(enemyGhost.gameObject),
                collectionCheck: collectionCheck,
                defaultCapacity: defaultCapacity,
                maxSize: maxSize
            );
        }

        public override void DestroyMobs()
        {
            for (int i = activeGhosts.Count - 1; i >= 0; i--)
            {
                if (activeGhosts[i] != null)
                {
                    activeGhosts[i].playerEnteredRoom = false;
                    activeGhosts[i].GetComponent<Ghost>().ResetStartImmune();
                    _ghostPool.Release(activeGhosts[i]);
                }
            }

            activeGhosts.Clear();
        }

        public override Enemy SpawnEnemy(Vector3 position)
        {
            Enemy enemy = _ghostPool.Get();
            enemy.transform.position = position;
            Physics.SyncTransforms();
            enemy.Init(_ghostPool, position, MyMultiplier);
            enemy.ResetEnemyState();
            enemy.GetComponent<Ghost>().ResetStartImmune();

            return enemy;
        }
    }
}