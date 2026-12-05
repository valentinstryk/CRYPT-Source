using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Pool;

namespace DungeonMaster.Scripts
{
    public class Skeleton : Enemy, IMelee
    {
        #region Fields

        [Header("Pool")]
        private IObjectPool<Enemy> _skeletonPull;

        [Header("Combat")]
        [SerializeField] private LayerMask playerLayer;
        [SerializeField] private float hitRange;
        [SerializeField] private GameObject attackSign;
        [SerializeField] private Transform attackPoint;
        [SerializeField] private bool eventTriggered = false;
        [SerializeField] private float dashSpeed;
        [field: SerializeField] public float dashDistanceJourney { get; set; }
        private float _baseDashDistanceJourney;
        private float _telegraphValue;
        private Vector3 _enemyDashDistance;
        private Vector3 _playerPos;
        private Vector3 _enemyStartPos;
        private readonly HashSet<GameObject> _hitObjects = new HashSet<GameObject>();

        private int _velocityHash;

        #endregion

        #region UnityMethods

        protected override void Awake()
        {
            base.Awake();
            _baseDashDistanceJourney = dashDistanceJourney;
        }

        protected void Start()
        {
            _velocityHash = Animator.StringToHash("Velocity");
            StateMachine.Initialize(PatrollingState);
        }

        private void Update()
        {
            StateMachine.CurrentEnemyState.EnemyAction();
            animator.SetFloat(_velocityHash, Rb.linearVelocity.magnitude);
            _playerPos = PlayerController.transform.position - transform.position;
        }

        #endregion

        #region PublicMethods

        public override void Attack()
        {
            if (!CanAttack) return;
            MeleeAttack();
        }

        public void MeleeAttack()
        {
            animator.SetFloat("AttackSpeed", CurrentAttackSpeed);
            StartCoroutine(StartAttack());
        }

        public override void ResetEnemyState()
        {
            base.ResetEnemyState();
            attackSign.SetActive(false);
        }

        public override void Init(IObjectPool<Enemy> pool, Vector3 position, InitParameters parameters)

        {
            _skeletonPull = pool;
            transform.position = position;


            StateMachine.SwitchState(PatrollingState);

            CurrentSpeed = desc.BaseSpeed * parameters.MvSpeed;
            CurrentAttackSpeed = desc.BaseAttackSpeed * parameters.AtSpeed;
            dashDistanceJourney = _baseDashDistanceJourney * parameters.DashDistance;
        }

        public void EnemyFootStepSound()
        {
            enemySource.PlayOneShot(
                SoundManager.Instance.SoundCollection.EnemyWalking[
                    Random.Range(0, SoundManager.Instance.SoundCollection.EnemyWalking.Length)]);
        }

        public void EnemySwingSound()
        {
            enemySource.PlayOneShot(SoundManager.Instance.SoundCollection.MeleeSwing);
        }

        #endregion

        #region PrivateMethods

        private IEnumerator StartAttack()
        {
            var playerMovement = PlayerController.Movement;
            _hitObjects.Clear();
            animator.SetTrigger("Damage");
            _telegraphValue = CurrentAttackSpeed / 2.2f;
            yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Attacking"));
            dashSpeed = 0;

            while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 0.80f)
            {
                if (!CanAttack)
                {
                    attackSign.SetActive(false);
                    yield break;
                }
                var anim = animator.GetCurrentAnimatorStateInfo(0);
                if (anim.normalizedTime < 0.4f)
                {
                    attackSign.SetActive(true);
                    animator.SetFloat("AttackSpeed", _telegraphValue);
                    _enemyStartPos = transform.position;
                    _playerPos = (playerMovement.transform.position - transform.position).normalized;
                    _enemyDashDistance = new Vector3(_enemyStartPos.x + (_playerPos.x * dashDistanceJourney),
                        transform.position.y,
                        _enemyStartPos.z + (_playerPos.z * dashDistanceJourney));
                    EnemyRotation(_playerPos);
                    yield return null;
                    continue;
                }

                attackSign.SetActive(false);
                dashSpeed += Time.deltaTime / 0.3f;
                animator.SetFloat("AttackSpeed", CurrentAttackSpeed);
                Rb.MovePosition(Vector3.Lerp(_enemyStartPos, _enemyDashDistance, dashSpeed));
                Rb.isKinematic = true;
                Collider[] hitObj = Physics.OverlapSphere(attackPoint.position, hitRange, playerLayer);
                foreach (var c in hitObj)
                {
                    if (!_hitObjects.Add(c.gameObject)) continue;
                    PlayerHit(CurrentDamage);
                }


                yield return null;
            }

            Rb.isKinematic = false;
        }


        protected override void Die()
        {
            if (!IsAlive) return;
            DieEffects();
            _skeletonPull.Release(this);
            IsAlive = false;
        }

        #endregion
    }
}