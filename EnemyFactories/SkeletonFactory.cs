using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace DungeonMaster.Scripts
{
    public class SkeletonFactory : EnemyFactory

    {
        private IObjectPool<Enemy> _skeletonPool;

        [Header("Pool")] [SerializeField] private int defaultCapacity;
        [SerializeField] private int maxSize;
        [SerializeField] private bool collectionCheck = true;
        [SerializeField] private Skeleton skeletonPrefab;
        public List<Enemy> activeSkeletons;


        protected override void Awake()
        {
            base.Awake();
            _skeletonPool = new ObjectPool<Enemy>(
                createFunc: () => Instantiate(skeletonPrefab, transform),
                actionOnGet: (skeleton) =>
                {
                    skeleton.gameObject.SetActive(true);
                    activeSkeletons.Add(skeleton);
                },
                actionOnRelease: (skeleton) =>
                {
                    activeSkeletons.Remove(skeleton);
                    skeleton.gameObject.SetActive(false);
                },
                actionOnDestroy: (skeleton) => Destroy(skeleton.gameObject),
                collectionCheck: collectionCheck,
                defaultCapacity: defaultCapacity,
                maxSize: maxSize
            );
        }

        public override Enemy SpawnEnemy(Vector3 position)
        {
            Enemy enemy = _skeletonPool.Get();
            enemy.transform.position = position;
            Physics.SyncTransforms();
            enemy.ResetEnemyState();
            enemy.Init(_skeletonPool, position, MyMultiplier);
            return enemy;
        }

        


        public override void DestroyMobs()
        {
            for (int i = activeSkeletons.Count - 1; i >= 0; i--)
            {
                if (activeSkeletons[i] != null)
                {
                    activeSkeletons[i].GetComponent<EnemyRagdoll>().DisableRagdoll();
                    activeSkeletons[i].playerEnteredRoom = false;
                    _skeletonPool.Release(activeSkeletons[i]);
                }
            }


            activeSkeletons.Clear();
        }
        
    }
}