using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

namespace DungeonMaster.Scripts
{
    public class EnemyBullet : Attackable
    {
        private IObjectPool<EnemyBullet> _enemyPool;
        private Ghost _ghostSource;
        [SerializeField] private LayerMask layerMask;

        public IObjectPool<EnemyBullet> EnemyPool
        {
            set => _enemyPool = value;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<PlayerHealth>() == true)
            {
                _enemyPool.Release(this);
                PlayerHit(_ghostSource.CurrentDamage);
            }

            else StartCoroutine(DestroyingCoroutine());
        }

        private IEnumerator DestroyingCoroutine()
        {
            yield return new WaitForSeconds(5f);
            _enemyPool.Release(this);
        }

        public void SetSource(Ghost ghost)
        {
            _ghostSource = ghost;
        }
    }
}