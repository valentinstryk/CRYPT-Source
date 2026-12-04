using UnityEngine;

namespace DungeonMaster.Scripts.StateMachine
{
    public class BossAttackingState : EnemyBaseState
    {
        private Boss boss;
        private PlayerMovement player;

        public BossAttackingState(Boss boss, EnemyStateManager manager, PlayerController playerController) : base(boss, manager, playerController)
        {
            player = GameObject.FindFirstObjectByType<PlayerMovement>();
            this.boss = boss;
        }

        public override void EnterState()
        {
            boss.animator.SetTrigger("Rage");
            SoundManager.Instance.PlayFxSound(SoundManager.Instance.SoundCollection.BossRoar);
        }

        public override void UpdateState()
        {
            base.UpdateState();
            var playerDirection = player.transform.position - enemy.transform.position;
            boss.EnemyRotation(playerDirection);
            enemy.Move(playerDirection.normalized * enemy.CurrentSpeed);
            
            if (checkDistance <= boss.MeleeDistance && boss.MeleeAvailable)
            {
                boss.EnemyRotation(playerDirection);
                boss.MeleeAttack();
            }

            if (checkDistance >= boss.RangeDistance && boss.RangeAvailable)
            {
                boss.EnemyRotation(playerDirection);
                boss.RangeAttack();
            }
        }

        public override void PhysicsUpdate()
        {
        }
    }
}