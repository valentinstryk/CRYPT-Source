using UnityEngine;

namespace DungeonMaster.Scripts.StateMachine
{
    public class EnemyAttackingState : EnemyBaseState
    {
        
        private bool _isAttacked;
        private float _nextTimeToAttack;
       
   

        public EnemyAttackingState(Enemy enemy, EnemyStateManager manager, PlayerController playerController) : base(enemy, manager,  playerController)
        {
        }

        public override void EnterState()
        {
        }

        protected override void UpdateState()
        {
            base.UpdateState();
            Enemy.EnemyRotation((Player.Movement.transform.position - Enemy.transform.position).normalized);
            if (CheckDistance > Enemy.CurrentAggroRadius)
            {
                Enemy.StateMachine.SwitchState(Enemy.ChaseState);
            }

            else if (CanAttack())
            {
                if (Enemy.CheckAnimationStatus()) return;
                Enemy.Attack();
                Enemy.StopAction();
                _nextTimeToAttack = Time.time + Enemy.CurrentAttackCooldown;
            }
        }

        protected override void PhysicsUpdate()
        {
        }

        private bool CanAttack()
        {
            return Time.time > _nextTimeToAttack &&
                   CheckDistance <= Enemy.CurrentAggroRadius &&
                   !Enemy.Rb.isKinematic &&
                   Enemy.CanAttack;
        }
    }
}