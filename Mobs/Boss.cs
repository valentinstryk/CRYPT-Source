using System;
using System.Collections;
using System.Collections.Generic;
using DungeonMaster.Scripts.StateMachine;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Pool;

namespace DungeonMaster.Scripts
{
    public class Boss : Enemy, IRange, IMelee

    {
        #region Fields

        [SerializeField] BossFightSO bossFight;

        [Header("Combat")]
        [SerializeField] private Transform attackPointLeft;
        [SerializeField] private Transform attackPointRight;
        [SerializeField] private float hitRange;
        [SerializeField] private LayerMask playerLayer;
        [SerializeField] private float rangeDistance;
        [SerializeField] private float meleeDistance;
        [SerializeField] private BossProjectile bossProjectile;
        [SerializeField] private BossProjectile bossBullet;
        [field: SerializeField] public float dashDistanceJourney { get; set; }
        [field: SerializeField] public float enemyProjectileSpeed { get; set; }
        private float _baseProjectileSpeed;
        private readonly HashSet<GameObject> _hitObjects = new HashSet<GameObject>();

        [Header("Attributes")]
        public float RangeDistance => rangeDistance;
        public float MeleeDistance => meleeDistance;

        public bool RangeAvailable => rangeAvailable;
        public bool MeleeAvailable => meleeAvailable;


        [Header("Combat Conditions")]
        [SerializeField] bool splashAvailable = true;
        [SerializeField] private bool meleeAvailable = true;
        [SerializeField] private bool rangeAvailable = true;


        [Header("Animation")]
        private int _velocityHash;
        public AnimationClip deathClip;

        [CanBeNull] public static event Action<Vector3> OnBossDeath;
        public BossAttackingState BossAttacking { get; private set; }

        #endregion


        #region UnityMethods

        protected override void Awake()
        {
            base.Awake();
            _baseProjectileSpeed = enemyProjectileSpeed;
            BossAttacking = new BossAttackingState(this, StateMachine, PlayerController);
        }

        protected void Start()
        {
            Rb.isKinematic = false;
            _velocityHash = Animator.StringToHash("Velocity");
            StateMachine.Initialize(PatrollingState);
            GameUIManager.Instance.SetBossValue(CurrentMaxHp);
        }


        void Update()
        {
            StateMachine.CurrentEnemyState.EnemyAction();
            animator.SetFloat(_velocityHash, Rb.linearVelocity.magnitude);
            if (playerEnteredRoom) GameUIManager.Instance.ShowBossUI();
        }

        #endregion

        #region PublicMethods

        public override void GetDamage(int value)
        {
            CurrentHp -= value;
            animator.SetTrigger("Hitted");
            GameUIManager.Instance.UpdateBossUI(CurrentHp);
            if (CurrentHp <= 0)
            {
                Die();
            }
        }


        public void MeleeAttack()
        {
            StartCoroutine(MeleeRoutine());
            animator.SetTrigger("MeleeTrigger");
            StartCoroutine(ActivateCooldown(bossFight.Melee));
        }


        public void RangeAttack()
        {
            StartCoroutine(RangeRoutine());
            enemySource.PlayOneShot(
                SoundManager.Instance.SoundCollection.BossRangeAttack);
            animator.SetTrigger("RangeTrigger");
            StartCoroutine(ActivateCooldown(bossFight.Range));
        }


        public override void Init(IObjectPool<Enemy> pool, Vector3 position, InitParameters parameters)
        {
            CurrentSpeed = desc.BaseSpeed * parameters.MvSpeed;
            CurrentAttackSpeed = desc.BaseAttackSpeed * parameters.AtSpeed;
            enemyProjectileSpeed = _baseProjectileSpeed * parameters.PrjSpeed;
        }

        public override void Attack()
        {
        }

        #endregion


        #region PrivateMethods

        private IEnumerator RangeRoutine()
        {
            var playerMovement = PlayerController.Movement;
            EnemyRotation(playerMovement.transform.position - transform.position);
            yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Range"));
            while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
            {
                if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.38f)
                {
                    if (bossBullet != null)
                    {
                        break;
                    }

                    var direction = (playerMovement.transform.position - attackPointRight.transform.position)
                        .normalized;
                    bossBullet = Instantiate(bossProjectile,
                        attackPointRight.transform.position - new Vector3(0, 0.30f, 0), Quaternion.identity);
                    bossBullet.SetSource(this);
                    bossBullet.Init(direction);
                    bossBullet.GetComponent<Rigidbody>().linearVelocity = direction * 10;
                    bossBullet.ActivateProjectile();
                }

                yield return null;
            }
        }

        private IEnumerator MeleeRoutine()
        {
            _hitObjects.Clear();
            yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Melee"));

            while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 0.70f)
            {
                //if (!canAttack) yield break;
                Rb.isKinematic = true;

                //attackSign.SetActive(true);
                Collider[] hitObj = Physics.OverlapSphere(attackPointRight.position, hitRange, playerLayer);
                foreach (var c in hitObj)
                {
                    if (!_hitObjects.Add(c.gameObject)) continue;
                    PlayerHit(CurrentDamage);
                }


                yield return null;
            }

            Rb.isKinematic = false;

            //attackSign.SetActive(false);
        }

        protected override void Die()
        {
            if (!IsAlive) return;
            IsAlive = false;
            StartCoroutine(BossAnimation());
            OnBossDeath?.Invoke(transform.position);
        }


        private IEnumerator ActivateCooldown(float value)
        {
            switch (value)
            {
                case var d when value == bossFight.Melee:
                    meleeAvailable = false;
                    yield return new WaitForSeconds(value);
                    meleeAvailable = true;
                    break;
                case var d when value == bossFight.Range:
                    rangeAvailable = false;
                    yield return new WaitForSeconds(value);
                    rangeAvailable = true;
                    break;
            }
        }

        private IEnumerator BossAnimation()
        {
            IsAlive = false;
            Rb.isKinematic = true;
            animator.SetTrigger("Die");
            yield return new WaitForSeconds(deathClip.length - 0.4f);
            Destroy(gameObject);
        }

        #endregion
    }
}