using DungeonMaster.Scripts.StateMachine;
using UnityEngine;
using UnityEngine.Pool;

namespace DungeonMaster.Scripts
{
    public abstract class Enemy : MonoBehaviour
    {
        public PlayerHealth playerHealth;
        public PlayerMovement playerMovement;
        public PlayerDash dash;
        public PlayerCoins coins;

        protected int Hp;
        protected int MaxHp = 100;
        public float Speed = 1f;
        protected Rigidbody rb;
        public float movementRange = 0.3f;
        public float aggroRadius;
        public int damage;
        public bool isAlive = true;
        public float attackCooldown;

        public Animator animator;
        public bool playerEnteredRoom;
        public bool isBoss;
        public bool canAttack = true;

        
        public GameObject coinEffect;
        public SoundCollection soundCollection;
        public int coinAmount = 3;

        public EnemyStateManager StateMachine { get; set; }
        public EnemyPatrollingState PatrollingState { get; set; }
        public EnemyChaseState ChaseState { get; set; }
        public EnemyAttackingState AttackingState { get; set; }


        protected void Awake()
        {
            StateMachine = gameObject.AddComponent<EnemyStateManager>();
            PatrollingState = new EnemyPatrollingState(this, StateMachine);
            ChaseState = new EnemyChaseState(this, StateMachine);
            AttackingState = new EnemyAttackingState(this, StateMachine);

            coins = FindFirstObjectByType<PlayerCoins>();
            rb = GetComponent<Rigidbody>();
            playerHealth = FindFirstObjectByType<PlayerHealth>();
            playerMovement = FindFirstObjectByType<PlayerMovement>();
            dash = FindFirstObjectByType<PlayerDash>();
        }

        public virtual void GetDamage(int damage)
        {
            Hp -= damage;
            animator.SetTrigger("Hitted");
            Debug.Log(Hp);
            if (Hp <= 0)
            {
                Die();
            }
        }

        public virtual void Attack()
        {
            if (dash.hitImmune) return;
            GameUIManager.Instance.TriggerHitIndication();
            playerHealth._hp -= damage;
            playerHealth.slider.value = playerHealth._hp;
            playerHealth.text.text = playerHealth.slider.value.ToString();
        }

        protected virtual void Die()
        {
            Destroy(gameObject);
        }

        protected virtual void DieEffects()
        {
            coins.playerCoinAmount += Random.Range(10, 20);
            Instantiate(coinEffect, transform.position, transform.rotation);
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.LeftAlt))
            {
                playerEnteredRoom = !playerEnteredRoom;
            }
        }

        public virtual void MoveToPlayer(Vector3 velocity)
        {
            rb.linearVelocity = velocity;
        }

        public virtual void EnemyRotation(Vector3 direction)
        {
            direction.y = 0;

            if (direction.sqrMagnitude < 0.001f) return;

            Quaternion targetRotation = Quaternion.LookRotation(direction);

            Quaternion newRotation = Quaternion.RotateTowards(rb.rotation, targetRotation, 360f * Time.deltaTime);

            rb.MoveRotation(newRotation);
        }

        public virtual bool CheckAnimationStatus()
        {
            bool isAnimating = false;
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.IsName("Attacking")) isAnimating = true;
            if (stateInfo.IsName("Rage")) isAnimating = true;
            if (stateInfo.IsName("Reaction")) isAnimating = true;
            if (animator.IsInTransition(0)) isAnimating = true;
            return isAnimating;
        }

        public virtual void ResetEnemyState()
        {
            playerEnteredRoom = false;
            isAlive = true;
            canAttack = true;
            Hp = MaxHp;
        }


        public abstract void Init(IObjectPool<Enemy> pool, Vector3 position);
    }
}