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

        public EnemyPatrollingState(Enemy enemy, EnemyStateManager manager) : base(enemy, manager)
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
            if (!_isWaiting)
            {
                _direction = _targetPos - enemy.transform.position;
                _direction.y = 0;
                enemy.EnemyRotation(_direction);
                enemy.MoveToPlayer(_direction.normalized * 3f);
                if (_direction.sqrMagnitude < 0.02f)
                {
                    enemy.MoveToPlayer(Vector3.zero);

                    _targetPos = GetRandomPointInCircle();
                    _isWaiting = true;
                    _currentTimer = 5f;
                }
            }
            else
            {
                enemy.MoveToPlayer(Vector3.zero);

                _currentTimer -= Time.deltaTime;

                if (_currentTimer <= 0)
                {
                    _isWaiting = false;
                }
            }

            if (enemy.playerEnteredRoom)
            {
                if (enemy.isBoss) enemy.animator.SetTrigger("Rage");
                enemy.StateMachine.SwitchState(enemy.ChaseState);
            }
        }

        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();
        }

        private Vector3 GetRandomPointInCircle()
        {
            Vector2 randomPoint = UnityEngine.Random.insideUnitCircle * enemy.movementRange;

            return new Vector3(_startPos.x + randomPoint.x, _startPos.y, _startPos.z + randomPoint.y);
        }
    }
}