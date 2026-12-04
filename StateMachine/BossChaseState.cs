using UnityEngine;

namespace DungeonMaster.Scripts.StateMachine
{
    public class BossChaseState : EnemyBaseState
    {
        private PlayerMovement player;
        private Boss boss;

        public BossChaseState(Boss boss, EnemyStateManager manager, PlayerController playerController) : base(boss, manager, playerController)
        {
            player = GameObject.FindFirstObjectByType<PlayerMovement>();
            this.boss = boss;
        }

        public override void EnterState()
        {
        }

        public override void UpdateState()
        {
            base.UpdateState();
            var playerDirection = player.transform.position - enemy.transform.position;
            playerDirection.y = 0f;

            enemy.EnemyRotation(playerDirection);
            enemy.Move(playerDirection.normalized * enemy.CurrentSpeed);
            if (checkDistance <= boss.CurrentAggroRadius)
            {
                boss.StateMachine.SwitchState(boss.BossAttacking);
            }
        }

        public override void PhysicsUpdate()
        {
        }
    }
}