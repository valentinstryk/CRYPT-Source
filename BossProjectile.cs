using System.Collections;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class BossProjectile : Attackable
    {
        public GameObject projectile;
        public float projDuration;
        public bool isProjectileActive;
        private Boss bossSource;
        private Vector3 projDirection;
        private Rigidbody rb;
        public float projSpeed;

        void Awake()
        {
            rb = GetComponent<Rigidbody>();
        }


        public void ActivateProjectile()
        {
            StartCoroutine(ProjRoutine());
        }

        IEnumerator ProjRoutine()
        {
            isProjectileActive = true;
            yield return new WaitForSeconds(projDuration);
            isProjectileActive = false;
            Destroy(transform.gameObject);
        }


        void FixedUpdate()
        {
            projDirection.y = 0;
            rb.linearVelocity = projDirection * projSpeed;
        }

        void OnCollisionEnter(Collision collision)
        {
            // if (!collision.gameObject.CompareTag("Walls")) return;
            Vector3 normal = collision.GetContact(0).normal;
            projDirection = Vector3.Reflect(projDirection, normal);
        }

        void OnTriggerEnter(Collider other)
        {
            if (!other.GetComponent<PlayerHealth>()) return;
            PlayerHit(bossSource.CurrentDamage);
        }

        public void Init(Vector3 direction)
        {
            projDirection = direction;
        }

        public void SetSource(Boss boss)
        {
            bossSource = boss;
        }
    }
}