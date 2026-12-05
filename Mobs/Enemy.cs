using System;
using System.Collections.Generic;
using DungeonMaster.Scripts.StateMachine;
using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;

// ReSharper disable MemberCanBeProtected.Global
// ReSharper disable MemberCanBePrivate.Global

namespace DungeonMaster.Scripts
{
    public abstract class Enemy : Attackable

    {
        protected PlayerController PlayerController;
        [SerializeField] protected EnemyDescription desc;

        [Header("Enemy Description")]
        protected int CurrentHp;
        public int CurrentMaxHp { get; protected set; }
        public float CurrentSpeed { get; protected set; }
        public float CurrentMovementRange { get; protected set; }
        public float CurrentAggroRadius { get; protected set; }
        public int CurrentDamage { get; protected set; }
        public float CurrentAttackCooldown { get; protected set; }
        public float CurrentAttackSpeed { get; protected set; }
        public int CurrentCoinDropAmount { get; protected set; }


        [Header("Enemy Conditions")]
        public bool CanAttack { get; protected set; }
        [field: SerializeField] public bool IsAlive { get; protected set; }
        public bool playerEnteredRoom;
        public bool isBoss;


        public Animator animator;


        public Rigidbody Rb { get; private set; }
        public GameObject coinEffect;
        public SoundCollection soundCollection;

        // ReSharper disable once MemberCanBeProtected.Global
        public EnemyPatrollingState PatrollingState { get; private set; }
        public EnemyStateManager StateMachine { get; private set; }
        public EnemyChaseState ChaseState { get; private set; }
        public EnemyAttackingState AttackingState { get; private set; }

        [SerializeField] protected AudioSource enemySource;


        public static event Action<int> OnEnemyDeath;
        public static event Action<int> EnemyHit;


        protected virtual void Awake()
        {
            CurrentMaxHp = desc.BaseMaxHp;
            CurrentHp = CurrentMaxHp;
            CurrentSpeed = desc.BaseSpeed;
            CurrentMovementRange = desc.BaseMovementRange;
            CurrentAggroRadius = desc.BaseAggroRadius;
            CurrentDamage = desc.BaseDamage;
            CurrentAttackCooldown = desc.BaseAttackCooldown;
            CurrentAttackSpeed = desc.BaseAttackSpeed;
            CurrentCoinDropAmount = desc.CoinDropAmount;
            isBoss = desc.IsBoss;

            IsAlive = true;
            CanAttack = true;

            PlayerController = FindFirstObjectByType<PlayerController>();

            StateMachine = gameObject.AddComponent<EnemyStateManager>();
            PatrollingState = new EnemyPatrollingState(this, StateMachine, PlayerController);
            ChaseState = new EnemyChaseState(this, StateMachine, PlayerController);
            AttackingState = new EnemyAttackingState(this, StateMachine, PlayerController);

            animator = GetComponentInChildren<Animator>();
            Rb = GetComponentInParent<Rigidbody>();
            enemySource = GetComponent<AudioSource>();

            CurrentAttackCooldown = Random.Range(CurrentAttackCooldown + 2f, CurrentAttackCooldown + 1.5f);
        }

        private void OnEnable()
        {
            RoomBehaviour.PlayerEnteredRoom += UpdateEnemyStatus;
        }

        private void OnDisable()
        {
            RoomBehaviour.PlayerEnteredRoom -= UpdateEnemyStatus;
        }

        public virtual void GetDamage(int value)
        {
            CurrentHp -= value;
            EnemyHit?.Invoke(value);
            if (CurrentHp <= 0)
            {
                Die();
            }
        }

        public struct InitParameters
        {
            public float AtSpeed;
            public float PrjSpeed;
            public float MvSpeed;
            public float DashDistance;

            public InitParameters(float mvSpeed, float atSpeed, float prjSpeed, float dashDistance)
            {
                MvSpeed = mvSpeed;
                AtSpeed = atSpeed;
                PrjSpeed = prjSpeed;
                DashDistance = dashDistance;
            }
        }

        public abstract void Attack();


        protected abstract void Die();

        protected virtual void DieEffects()
        {
            var randomCoinAmount = Random.Range(0, CurrentCoinDropAmount);
            OnEnemyDeath?.Invoke(randomCoinAmount);
            Instantiate(coinEffect, transform.position, transform.rotation);
        }

        public void EnableAttack(bool flag)
        {
            CanAttack = flag;
        }


        public void Move(Vector3 velocity)
        {
            Rb.linearVelocity = velocity;
        }

        public void EnemyRotation(Vector3 direction)
        {
            direction.y = 0;

            if (direction.sqrMagnitude < 0.001f) return;

            Quaternion targetRotation = Quaternion.LookRotation(direction);

            Quaternion newRotation = Quaternion.RotateTowards(Rb.rotation, targetRotation, 360f * Time.deltaTime);

            Rb.MoveRotation(newRotation);
        }

        public bool CheckAnimationStatus()
        {
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            return stateInfo.IsTag("Busy") || animator.IsInTransition(0);
        }

        public virtual void ResetEnemyState()
        {
            if (transform.TryGetComponent<EnemyRagdoll>(out var ragdoll)) ragdoll.DisableRagdoll();
            Rb.isKinematic = false;
            playerEnteredRoom = false;
            IsAlive = true;
            CanAttack = true;
            CurrentHp = CurrentMaxHp;
        }

        public void StopAction()
        {
            if (Rb.isKinematic) return;
            Rb.angularVelocity = Vector3.zero;
            Move(Vector3.zero);
            EnemyRotation(Vector3.zero);
        }

        private void UpdateEnemyStatus(bool flag)
        {
            playerEnteredRoom = flag;
        }


        public abstract void Init(IObjectPool<Enemy> pool, Vector3 position, InitParameters parameters);
    }
}