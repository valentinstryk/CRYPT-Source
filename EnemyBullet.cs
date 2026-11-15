using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

namespace DungeonMaster.Scripts
{
    public class EnemyBullet : MonoBehaviour
    {
        private IObjectPool<EnemyBullet> enemyPool;
        private bool damageDisabled = false;

        public IObjectPool<EnemyBullet> EnemyPool
        {
            set => enemyPool = value;
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<PlayerHealth>() == true && !damageDisabled) 
            {
                Debug.Log(other.gameObject.name);
                other.GetComponent<PlayerHealth>()._hp -= 1;
                other.GetComponent<PlayerHealth>().slider.value = other.GetComponent<PlayerHealth>()._hp;
                other.GetComponent<PlayerHealth>().text.text =
                    other.GetComponent<PlayerHealth>().slider.value.ToString();
                enemyPool.Release(this);
                GameUIManager.Instance.TriggerHitIndication();
            }
            
            else if (other.CompareTag("Walls"))
            {
                enemyPool.Release(this);
            }
        }

        void DisableDamage()
        {
            damageDisabled = true;
        }

        void EnableDamage()
        {
            damageDisabled = false;
        }

        void OnEnable() => PlayerDash.playerDashed += DisableDamage;
        void OnDisable() => PlayerDash.playerDashed +=  EnableDamage;

    }
}