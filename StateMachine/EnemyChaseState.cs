using UnityEngine;

namespace DungeonMaster.Scripts.StateMachine
{
    public class EnemyChaseState : EnemyBaseState
    {
        private PlayerMovement _player;
        private Vector3 _offset;
        private float _lastOffsetTime;

        public EnemyChaseState(Enemy enemy, EnemyStateManager manager, PlayerController playerController) : base(enemy,
            manager, playerController)
        {
            _player = Object.FindFirstObjectByType<PlayerMovement>();
        }

        public override void EnterState()
        {
        }

        protected override void UpdateState()
        {
            base.UpdateState();
            var playerDirection = _player.transform.position - Enemy.transform.position;

            playerDirection.y = 0f;


            if (Time.time - _lastOffsetTime > 1.5f)
            {
                GenerateNewOffset();
            }

            var targetPosition = _player.transform.position + _offset;

            var moveDirection = targetPosition - Enemy.transform.position;
            moveDirection.y = 0;


            Enemy.Move(moveDirection.normalized * Enemy.CurrentSpeed);
            Enemy.EnemyRotation(playerDirection);

            if (CheckDistance <= Enemy.CurrentAggroRadius)
            {
                Enemy.StateMachine.SwitchState(Enemy.AttackingState);
            }
        }

        private void GenerateNewOffset()
        {
            var randomPoint = Random.insideUnitCircle.normalized * Random.Range(1f, 1.5f);
            _offset = new Vector3(randomPoint.x, 0, randomPoint.y);
            _lastOffsetTime = Time.time;
        }

        protected override void PhysicsUpdate()
        {
        }
    }
}