using UnityEngine;

namespace DungeonMaster.Scripts.StateMachine
{
    public class EnemyPatrollingState : EnemyBaseState
    {
        private Vector3 _direction;
        private Vector3 _targetPos;
        [SerializeField] private float _newPointCooldown;
        [SerializeField] private float _readyToGo = 2f;
        [SerializeField] private Vector3 _startPos;
        private float _currentTimer = 5f;
        private bool _isWaiting = false;

        public EnemyPatrollingState(Enemy enemy, EnemyStateManager manager, PlayerController playerController) : base(
            enemy, manager, playerController)
        {
        }


        public override void EnterState()
        {
            base.EnterState();
            _startPos = enemy.transform.position;
            _targetPos = GetRandomPointInCircle();
        }

        public override void UpdateState()
        {
            base.UpdateState();
            if (!_isWaiting && !enemy.Rb.isKinematic)
            {
                _direction = _targetPos - enemy.transform.position;
                _direction.y = 0;
                enemy.EnemyRotation(_direction);
                enemy.Move(_direction.normalized * enemy.CurrentMovementRange);
                if (_direction.sqrMagnitude < 0.02f)
                {
                    enemy.Move(Vector3.zero);

                    _targetPos = GetRandomPointInCircle();
                    _isWaiting = true;
                    _currentTimer = 5f;
                }
            }
            else if (_isWaiting && !enemy.Rb.isKinematic)
            {
                enemy.Move(Vector3.zero);

                _currentTimer -= Time.deltaTime;

                if (_currentTimer <= 0)
                {
                    _isWaiting = false;
                }
            }

            if (enemy.isBoss && enemy.playerEnteredRoom)
            {
                var boss = (Boss)enemy;
                boss.animator.SetTrigger("Rage");
                enemy.StateMachine.SwitchState((boss.BossAttacking));
            }

            else if (enemy.playerEnteredRoom)
            {
                enemy.StateMachine.SwitchState(enemy.ChaseState);
            }
        }

        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();
        }

        private Vector3 GetRandomPointInCircle()
        {
            Vector2 randomPoint = UnityEngine.Random.insideUnitCircle * enemy.CurrentMovementRange;

            return new Vector3(_startPos.x + randomPoint.x, _startPos.y, _startPos.z + randomPoint.y);
        }
    }
}