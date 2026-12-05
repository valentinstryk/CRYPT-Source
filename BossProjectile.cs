using System.Collections;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class BossProjectile : Attackable
    {
        private Boss _bossSource;
        private Vector3 _projDirection;
        private Rigidbody _rb;
        [SerializeField] private float projSpeed;
        [SerializeField] private float projDuration;

        void Awake()
        {
            _rb = GetComponent<Rigidbody>();
        }


        public void ActivateProjectile()
        {
            StartCoroutine(ProjRoutine());
        }

        IEnumerator ProjRoutine()
        {
            yield return new WaitForSeconds(projDuration);
            Destroy(transform.gameObject);
        }


        void FixedUpdate()
        {
            _projDirection.y = 0;
            _rb.linearVelocity = _projDirection * projSpeed;
        }

        void OnCollisionEnter(Collision collision)
        {
            // if (!collision.gameObject.CompareTag("Walls")) return;
            Vector3 normal = collision.GetContact(0).normal;
            _projDirection = Vector3.Reflect(_projDirection, normal);
        }

        void OnTriggerEnter(Collider other)
        {
            if (!other.GetComponent<PlayerHealth>()) return;
            PlayerHit(_bossSource.CurrentDamage);
        }

        public void Init(Vector3 direction)
        {
            _projDirection = direction;
        }

        public void SetSource(Boss boss)
        {
            _bossSource = boss;
        }
    }
}