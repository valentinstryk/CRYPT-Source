using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class EnemyRagdoll : MonoBehaviour
    {
        public Rigidbody[] rigidbodies;
        public Avatar avatar;
        public List<Collider> ragdollParts;
        public Rigidbody currentRigidBody;
        public Animator animator;
        private Vector3 _enemyPosition;
        public Transform enemyAnchor;

        void Awake()
        {
            currentRigidBody = GetComponent<Rigidbody>();
            rigidbodies = GetComponentsInChildren<Rigidbody>();
            animator = GetComponentInChildren<Animator>();
            SetRagdollParts();
            DisableAwakeRagdoll();
        }

        void SetRagdollParts()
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

        void DisableAwakeRagdoll()
        {
            foreach (var r in rigidbodies)
            {
                r.isKinematic = true;
            }

            foreach (var c in ragdollParts)
            {
                c.isTrigger = true;
            }

            currentRigidBody.isKinematic = false;
            animator.enabled = true;
            animator.avatar = avatar;
        }

        public void DisableRagdoll()
        {
            foreach (var r in rigidbodies)
            {
                r.isKinematic = true;
            }

            foreach (var c in ragdollParts)
            {
                c.isTrigger = true;
            }

            //transform.GetComponent<Enemy>().CanAttack = true;
            currentRigidBody.isKinematic = false;
            animator.enabled = true;
            animator.avatar = avatar;
            _enemyPosition.y = transform.position.y;
            transform.position = _enemyPosition;
        }

        public void EnableRagdoll()
        {
            foreach (var r in rigidbodies)
            {
                r.isKinematic = false;
            }

            foreach (var c in ragdollParts)
            {
                c.isTrigger = false;
            }

            currentRigidBody.isKinematic = true;
            animator.enabled = false;
            animator.avatar = null;
            StartCoroutine(RagdollRoutine());
        }

        IEnumerator RagdollRoutine()
        {
            yield return new WaitForSeconds(1.5f);
            _enemyPosition = enemyAnchor.transform.position;
            DisableRagdoll();
        }
    }
}