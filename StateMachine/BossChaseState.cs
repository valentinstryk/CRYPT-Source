using UnityEngine;

namespace DungeonMaster.Scripts.StateMachine
{
    public class BossChaseState : EnemyBaseState
    {
        private readonly PlayerMovement _player;
        private readonly Boss _boss;

        public BossChaseState(Boss boss, EnemyStateManager manager, PlayerController playerController) : base(boss, manager, playerController)
        {
            _player = GameObject.FindFirstObjectByType<PlayerMovement>();
            this._boss = boss;
        }

        public override void EnterState()
        {
        }

        protected override void UpdateState()
        {
            base.UpdateState();
            var playerDirection = _player.transform.position - Enemy.transform.position;
            playerDirection.y = 0f;

            Enemy.EnemyRotation(playerDirection);
            Enemy.Move(playerDirection.normalized * Enemy.CurrentSpeed);
            if (CheckDistance <= _boss.CurrentAggroRadius)
            {
                _boss.StateMachine.SwitchState(_boss.BossAttacking);
            }
        }

        protected override void PhysicsUpdate()
        {
        }
    }
}