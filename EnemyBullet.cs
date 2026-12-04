using System;
using System.Collections;

using UnityEngine;
using UnityEngine.Pool;

namespace DungeonMaster.Scripts
{
    public class EnemyBullet : Attackable
    {
        private IObjectPool<EnemyBullet> enemyPool;
        private bool damageDisabled = false;
        private Ghost _ghostSource;
        [SerializeField] private LayerMask layerMask;

        public IObjectPool<EnemyBullet> EnemyPool
        {
            set => enemyPool = value;
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<PlayerHealth>() == true)
            {
                enemyPool.Release(this);
                PlayerHit(_ghostSource.CurrentDamage);
            }

            else if ((layerMask.value & (1 << other.gameObject.layer)) != 0)
            {
                enemyPool.Release(this);
            }
        }

      
        public void SetSource(Ghost ghost)
        {
            _ghostSource = ghost;
        }
    }
}