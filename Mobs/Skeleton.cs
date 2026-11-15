using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace DungeonMaster.Scripts
{
    public class Skeleton : Enemy
    {
        private IObjectPool<Enemy> _skeletonPull;
        public LayerMask playerLayer;
        public float hitRange;
        private HashSet<GameObject> hitObjects = new HashSet<GameObject>();
        public GameObject attackSign;
        [SerializeField] private Transform attackPoint;

        private int VelocityHash;


        protected void Start()
        {
            VelocityHash = Animator.StringToHash("Velocity");
            Hp = MaxHp;
            StateMachine.Initialize(PatrollingState);
        }

        void Update()
        {
            StateMachine.CurrentEnemyState.UpdateState();

            animator.SetFloat(VelocityHash, rb.linearVelocity.magnitude);
        }

        public override void Attack()
        {
            StartCoroutine(StartAttack());
        }

        IEnumerator StartAttack()
        {
          
            hitObjects.Clear();
            yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Attacking"));

            while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
            {
                if (!canAttack) yield break;  
                rb.isKinematic = true;
                attackSign.SetActive(true);
                Collider[] hitObj = Physics.OverlapSphere(attackPoint.position, hitRange, playerLayer);
                foreach (var c in hitObj)
                {
                    if (!hitObjects.Add(c.gameObject)) continue;
                    Debug.Log("Я попал по" + c.gameObject.name);

                    playerHealth._hp -= damage;
                    playerHealth.slider.value = playerHealth._hp;
                    playerHealth.text.text = playerHealth.slider.value.ToString();
                    GameUIManager.Instance.TriggerHitIndication();
                }


                yield return null;
            }

            rb.isKinematic = false;

            attackSign.SetActive(false);
        }


        void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, hitRange);
        }

        public override void GetDamage(int damage)
        {
            Hp -= damage;
            Debug.Log(Hp);
            if (Hp <= 0)
            {
                Die();
            }
        }

        public override void Init(IObjectPool<Enemy> pool, Vector3 position)
        {
            _skeletonPull = pool;
            transform.position = position;

            StateMachine.SwitchState(PatrollingState);
        }

        protected override void Die()
        {
            DieEffects();

            _skeletonPull.Release(this);
        }
    }
}