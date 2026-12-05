using UnityEngine;

namespace DungeonMaster.Scripts.StateMachine
{
    public class EnemyPatrollingState : EnemyBaseState
    {
        private Vector3 _direction;
        private Vector3 _targetPos;
        private Vector3 _startPos;
        private float _currentTimer = 5f;
        private bool _isWaiting = false;

        public EnemyPatrollingState(Enemy enemy, EnemyStateManager manager, PlayerController playerController) : base(
            enemy, manager, playerController)
        {
        }


        public override void EnterState()
        {
            base.EnterState();
            _startPos = Enemy.transform.position;
            _targetPos = GetRandomPointInCircle();
        }

        protected override void UpdateState()
        {
            base.UpdateState();
            switch (_isWaiting)
            {
                case false when !Enemy.Rb.isKinematic:
                {
                    _direction = _targetPos - Enemy.transform.position;
                    _direction.y = 0;
                    Enemy.EnemyRotation(_direction);
                    Enemy.Move(_direction.normalized * Enemy.CurrentMovementRange);
                    if (_direction.sqrMagnitude < 0.02f)
                    {
                        Enemy.Move(Vector3.zero);

                        _targetPos = GetRandomPointInCircle();
                        _isWaiting = true;
                        _currentTimer = 5f;
                    }

                    break;
                }
                case true when !Enemy.Rb.isKinematic:
                {
                    Enemy.Move(Vector3.zero);

                    _currentTimer -= Time.deltaTime;

                    if (_currentTimer <= 0)
                    {
                        _isWaiting = false;
                    }

                    break;
                }
            }

            if (Enemy.isBoss && Enemy.playerEnteredRoom)
            {
                var boss = (Boss)Enemy;
                boss.animator.SetTrigger("Rage");
                Enemy.StateMachine.SwitchState((boss.BossAttacking));
            }

            else if (Enemy.playerEnteredRoom)
            {
                Enemy.StateMachine.SwitchState(Enemy.ChaseState);
            }
        }

        protected override void PhysicsUpdate()
        {
            base.PhysicsUpdate();
        }

        private Vector3 GetRandomPointInCircle()
        {
            var randomPoint = UnityEngine.Random.insideUnitCircle * Enemy.CurrentMovementRange;

            return new Vector3(_startPos.x + randomPoint.x, _startPos.y, _startPos.z + randomPoint.y);
        }
    }
}