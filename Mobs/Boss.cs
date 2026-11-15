using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Pool;

namespace DungeonMaster.Scripts
{
    public class Boss : Enemy

    {
        private int VelocityHash;
        public AnimationClip deathClip;
        [CanBeNull] public static event Action<Vector3> OnBossDeath;
        private HashSet<GameObject> hitObjects;
        [SerializeField] private Transform attackPoint;
        [SerializeField] private float hitRange;
        [SerializeField] private LayerMask playerLayer;


        protected void Start()
        {
            rb.isKinematic = false;

            isBoss = true;
            MaxHp = 500;
            Hp = MaxHp;

            VelocityHash = Animator.StringToHash("Velocity");
            StateMachine.Initialize(PatrollingState);
            GameUIManager.Instance.SetBossValue(MaxHp);
        }


        void Update()
        {
            StateMachine.CurrentEnemyState.UpdateState();
            animator.SetFloat(VelocityHash, rb.linearVelocity.magnitude);
            if (playerEnteredRoom) GameUIManager.Instance.ShowBossUI();
        }


        protected override void Die()
        {
            StartCoroutine(BossAnimation());
            OnBossDeath?.Invoke(transform.position);
        }


        public override void GetDamage(int damage)
        {
            Hp -= damage;
            animator.SetTrigger("Hitted");
            GameUIManager.Instance.UpdateBossUI(Hp);
            Debug.Log(Hp);
            if (Hp <= 0)
            {
                Die();
            }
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
                rb.isKinematic = true;
                //attackSign.SetActive(true);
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

            //attackSign.SetActive(false);
        }

        private void DashAttack()
        {
        }

        private void RangedAttack()
        {
        }


        public override void Init(IObjectPool<Enemy> pool, Vector3 position)
        {
        }


        private IEnumerator BossAnimation()
        {
            isAlive = false;
            rb.isKinematic = true;
            animator.SetTrigger("Die");
            yield return new WaitForSeconds(deathClip.length - 0.4f);
            Destroy(gameObject);
        }
    }
}