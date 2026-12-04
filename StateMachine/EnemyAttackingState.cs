using UnityEngine;

namespace DungeonMaster.Scripts.StateMachine
{
    public class EnemyAttackingState : EnemyBaseState
    {
        
        private bool _isAttacked;
        private float nextTimeToAttack;
       
   

        public EnemyAttackingState(Enemy enemy, EnemyStateManager manager, PlayerController playerController) : base(enemy, manager,  playerController)
        {
        }

        public override void EnterState()
        {
        }

        public override void UpdateState()
        {
            base.UpdateState();
            enemy.EnemyRotation((Player.Movement.transform.position - enemy.transform.position).normalized);
            if (checkDistance > enemy.CurrentAggroRadius)
            {
                enemy.StateMachine.SwitchState(enemy.ChaseState);
            }

            else if (CanAttack())
            {
                if (enemy.CheckAnimationStatus()) return;
                enemy.Attack();
                enemy.StopAction();
                nextTimeToAttack = Time.time + enemy.CurrentAttackCooldown;
            }
        }

        public override void PhysicsUpdate()
        {
        }

        private bool CanAttack()
        {
            return Time.time > nextTimeToAttack &&
                   checkDistance <= enemy.CurrentAggroRadius &&
                   !enemy.Rb.isKinematic &&
                   enemy.CanAttack;
        }
    }
}