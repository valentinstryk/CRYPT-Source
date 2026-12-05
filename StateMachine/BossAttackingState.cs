using UnityEngine;

namespace DungeonMaster.Scripts.StateMachine
{
    public class BossAttackingState : EnemyBaseState
    {
        private readonly Boss _boss;
        private readonly PlayerMovement _player;

        public BossAttackingState(Boss boss, EnemyStateManager manager, PlayerController playerController) : base(boss,
            manager, playerController)
        {
            _player = GameObject.FindFirstObjectByType<PlayerMovement>();
            this._boss = boss;
        }

        public override void EnterState()
        {
            _boss.animator.SetTrigger("Rage");
            SoundManager.Instance.PlayFxSound(SoundManager.Instance.SoundCollection.BossRoar);
        }

        protected override void UpdateState()
        {
            base.UpdateState();
            var playerDirection = _player.transform.position - Enemy.transform.position;
            _boss.EnemyRotation(playerDirection);
            Enemy.Move(playerDirection.normalized * Enemy.CurrentSpeed);

            if (CheckDistance <= _boss.MeleeDistance && _boss.MeleeAvailable)
            {
                _boss.EnemyRotation(playerDirection);
                _boss.MeleeAttack();
            }

            if (CheckDistance >= _boss.RangeDistance && _boss.RangeAvailable)
            {
                _boss.EnemyRotation(playerDirection);
                _boss.RangeAttack();
            }
        }

        protected override void PhysicsUpdate()
        {
        }
    }
}