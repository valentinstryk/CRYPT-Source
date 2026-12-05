using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

namespace DungeonMaster.Scripts
{
    public class Ghost : Enemy, IRange
    {
        #region Fields

        [Header("ProjectilePool")]
        private IObjectPool<EnemyBullet> _enemyBullets;
        [SerializeField] private EnemyBullet enemyBullet;
        [SerializeField] private Transform enemyFirePoint;
        [SerializeField] private int maxSize;
        [SerializeField] private int defaultCapacity;
        [SerializeField] private bool collectionCheck = true;
        private Transform _projectileHolder;

        [Header("Basic")]
        private IObjectPool<Enemy> _enemyPool;
        private float _baseProjSpeed;
        [field: SerializeField] public float enemyProjectileSpeed { get; set; }


        [Header("Conditions")]
        private bool _timerStarted;
        private float _startTime;
        private bool _readyToAttack = false;

        #endregion


        #region UnityMethods

        protected override void Awake()
        {
            base.Awake();

            _projectileHolder = GameObject.FindGameObjectWithTag("EnemyBulletHolder").transform;
            _baseProjSpeed = enemyProjectileSpeed;
            _enemyBullets = new ObjectPool<EnemyBullet>(EnemyBulletCreation, OnEnemyBulletActive, OnEnemyBulletRelease,
                OnEnemyBulletDestroy, collectionCheck, defaultCapacity, maxSize);
        }

        void Start()
        {
            StateMachine.Initialize(PatrollingState);
        }

        void Update()
        {
            CheckGround();
            StateMachine.CurrentEnemyState.EnemyAction();

            if (playerEnteredRoom && IsAlive && !_timerStarted)
            {
                StartCoroutine(StartImmune());
            }
        }

        #endregion


        #region Pool

        private EnemyBullet EnemyBulletCreation()
        {
            EnemyBullet eBullet = Instantiate(enemyBullet, enemyFirePoint.position, Quaternion.identity,
                _projectileHolder);
            eBullet.EnemyPool = _enemyBullets;
            eBullet.SetSource(this);
            return eBullet;
        }

        private void OnEnemyBulletActive(EnemyBullet bullet)
        {
            bullet.gameObject.SetActive(true);
        }

        private void OnEnemyBulletRelease(EnemyBullet bullet)
        {
            bullet.gameObject.SetActive(false);
        }

        private void OnEnemyBulletDestroy(EnemyBullet bullet)
        {
            Destroy(bullet.gameObject);
        }

        public override void Init(IObjectPool<Enemy> pool, Vector3 position, InitParameters parameters)

        {
            _enemyPool = pool;
            transform.position = position;

            CurrentSpeed = desc.BaseSpeed * parameters.MvSpeed;
            enemyProjectileSpeed = _baseProjSpeed * parameters.PrjSpeed;

            StateMachine.SwitchState(PatrollingState);
        }

        #endregion


        #region PublicMethods

        public override void Attack()
        {
            if (!CanAttack) return;
            RangeAttack();
        }

        public void RangeAttack()
        {
            //  if (!_readyToAttack) return;
            enemySource.PlayOneShot(
                SoundManager.Instance.SoundCollection.RangeAttack[
                    Random.Range(0, SoundManager.Instance.SoundCollection.RangeAttack.Length)]);
            var shootingDirection = CalculateEnemyBulletDirection().normalized;
            var projectile = _enemyBullets.Get();
            projectile.transform.position = enemyFirePoint.position;
            projectile.GetComponent<Rigidbody>().linearVelocity = shootingDirection * enemyProjectileSpeed;
        }

        public void ResetStartImmune()
        {
            CanAttack = false;
            //_readyToAttack = false;
        }

        #endregion


        #region PrivateMethods

        private Vector3 CalculateEnemyBulletDirection()
        {
            var playerMovement = PlayerController.Movement;
            var distance = Vector3.Distance(playerMovement.transform.position, enemyFirePoint.transform.position);
            Vector3 futureDirection;
            var bulletReachSpeed = distance / enemyProjectileSpeed;

            if (playerMovement.CharacterController.velocity.sqrMagnitude < 0.2f)
            {
                futureDirection = playerMovement.transform.position - enemyFirePoint.transform.position;
                return futureDirection;
            }

            var futurePlayerPosition = playerMovement.transform.position +
                                       playerMovement.CharacterController.velocity * bulletReachSpeed;
            futureDirection = futurePlayerPosition - transform.position;
            //     var direction = playerHealth.transform.position - enemyFirePoint.position;
            return futureDirection;
        }

        private void CheckGround()
        {
            var transformPosition = transform.position;
            if (transformPosition.y < 1.5)
            {
                transformPosition.y = 1.6f;
                transform.position = transformPosition;
            }
        }

        private IEnumerator StartImmune()
        {
            yield return new WaitForSeconds(2);
            //_timerStarted = true;
            //_readyToAttack = true;
            CanAttack = true;
        }

        protected override void Die()
        {
            if (!IsAlive) return;
            IsAlive = false;
            DieEffects();
            _enemyPool.Release(this);
        }

        #endregion
    }
}