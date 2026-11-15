using UnityEngine;
using UnityEngine.Pool;

namespace DungeonMaster.Scripts
{
    public class Ghost : Enemy
    {
        public EnemyBullet enemyBullet;
        public Transform enemyFirePoint;
        private IObjectPool<EnemyBullet> _enemyBullets;
        private IObjectPool<Enemy> _enemyPool;
        [SerializeField] private int maxSize;
        [SerializeField] private int defaultCapacity;
        public bool isHitted = false;
        public float enemyProjectileSpeed;

        [SerializeField] private bool collectionCheck = true;

        void Awake()
        {
            base.Awake();

            _enemyBullets = new ObjectPool<EnemyBullet>(EnemyBulletCreation, OnEnemyBulletActive, OnEnemyBulletRelease,
                OnEnemyBulletDestroy, collectionCheck, defaultCapacity, maxSize);
        }

        void Start()
        {
            movementRange = 3f;
            damage = 1;
            aggroRadius = 9f;
            MaxHp = 70;
            Hp = MaxHp;
            StateMachine.Initialize(PatrollingState);
        }

        void Update()
        {
            CheckGround();
            StateMachine.CurrentEnemyState.UpdateState();
        }

        EnemyBullet EnemyBulletCreation()
        {
            EnemyBullet eBullet = Instantiate(enemyBullet, enemyFirePoint.position, Quaternion.identity);
            eBullet.EnemyPool = _enemyBullets;
            return eBullet;
        }

        void OnEnemyBulletActive(EnemyBullet bullet)
        {
            bullet.gameObject.SetActive(true);
        }

        void OnEnemyBulletRelease(EnemyBullet bullet)
        {
            bullet.gameObject.SetActive(false);
        }

        void OnEnemyBulletDestroy(EnemyBullet bullet)
        {
            Destroy(bullet.gameObject);
        }

        public override void Init(IObjectPool<Enemy> pool, Vector3 position)
        {
            _enemyPool = pool;
            transform.position = position;
            
            StateMachine.SwitchState(PatrollingState);
        }

        public override void Attack()
        {
            var shootingDirection = CalculateEnemyBulletDirection().normalized;
            var projectile = _enemyBullets.Get();
            projectile.transform.position = enemyFirePoint.position;
            projectile.GetComponent<Rigidbody>().linearVelocity = shootingDirection * enemyProjectileSpeed;
        }

        private Vector3 CalculateEnemyBulletDirection()
        {
            var distance = Vector3.Distance(playerMovement.transform.position, enemyFirePoint.transform.position);
            Vector3 futureDirection;
            var bulletReachSpeed = distance / enemyProjectileSpeed;

            if (playerMovement._characterController.velocity.sqrMagnitude < 0.2f)
            {
                futureDirection = playerMovement.transform.position - enemyFirePoint.transform.position;
                return futureDirection;
            }

            var futurePlayerPosition = playerMovement.transform.position +
                              playerMovement._characterController.velocity * bulletReachSpeed;
            futureDirection =  futurePlayerPosition - transform.position;
            //     var direction = playerHealth.transform.position - enemyFirePoint.position;
            return futureDirection;
        }

        protected override void Die()
        {
            DieEffects();
            _enemyPool.Release(this);
        }

        private void CheckGround()
        {
            var transformPosition = transform.position;
            if (transformPosition.y < 1.5)
            {
                transformPosition.y = 2f;
                transform.position = transformPosition;
            }
        }
    }
}