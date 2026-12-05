using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class EnemyRagdoll : MonoBehaviour
    {
        [SerializeField] private Avatar avatar;
        [SerializeField] private List<Collider> ragdollParts;
        [SerializeField] private Transform enemyAnchor;
        [SerializeField] private Enemy enemy;
        private Rigidbody[] _rigidbodies;
        private Rigidbody _currentRigidbody;
        private Animator _animator;
        private Vector3 _enemyPosition;

        private void Awake()
        {
            enemy = GetComponent<Enemy>();
            _currentRigidbody = GetComponent<Rigidbody>();
            _rigidbodies = GetComponentsInChildren<Rigidbody>();
            _animator = GetComponentInChildren<Animator>();
            SetRagdollParts();
            DisableAwakeRagdoll();
        }

        private void SetRagdollParts()
        {
            Collider[] colliders = this.gameObject.GetComponentsInChildren<Collider>();
            foreach (var c in colliders)
            {
                if (c.gameObject != this.gameObject)
                {
                    c.isTrigger = true;
                    ragdollParts.Add(c);
                }
            }
        }

        private void DisableAwakeRagdoll()
        {
            foreach (var r in _rigidbodies)
            {
                r.isKinematic = true;
            }

            foreach (var c in ragdollParts)
            {
                c.isTrigger = true;
            }

            _currentRigidbody.isKinematic = false;
            _animator.enabled = true;
            _animator.avatar = avatar;
        }

        public void DisableRagdoll()
        {
            enemy.EnableAttack(true);
            foreach (var r in _rigidbodies)
            {
                r.isKinematic = true;
            }

            foreach (var c in ragdollParts)
            {
                c.isTrigger = true;
            }

            //transform.GetComponent<Enemy>().CanAttack = true;
            _currentRigidbody.isKinematic = false;
            _animator.enabled = true;
            _animator.avatar = avatar;
            _enemyPosition.y = transform.position.y;
            transform.position = _enemyPosition;
        }

        public void EnableRagdoll()
        {
            enemy.EnableAttack(false);
            foreach (var r in _rigidbodies)
            {
                r.isKinematic = false;
            }

            foreach (var c in ragdollParts)
            {
                c.isTrigger = false;
            }

            _currentRigidbody.isKinematic = true;
            _animator.enabled = false;
            _animator.avatar = null;
            StartCoroutine(RagdollRoutine());
        }

        private IEnumerator RagdollRoutine()
        {
            yield return new WaitForSeconds(1.5f);
            _enemyPosition = enemyAnchor.transform.position;
            DisableRagdoll();
        }
    }
}