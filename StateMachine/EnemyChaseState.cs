using UnityEngine;

namespace DungeonMaster.Scripts.StateMachine
{
    public class EnemyChaseState : EnemyBaseState
    {
        public PlayerMovement player;
        private Vector3 _startPos;
        public Vector3 offset;
        public float lastOffsetTime;

        public EnemyChaseState(Enemy enemy, EnemyStateManager manager, PlayerController playerController) : base(enemy,
            manager, playerController)
        {
            player = GameObject.FindFirstObjectByType<PlayerMovement>();
        }

        public override void EnterState()
        {
            _startPos = player.transform.position;
        }

        public override void UpdateState()
        {
            base.UpdateState();
            var playerDirection = player.transform.position - enemy.transform.position;

            playerDirection.y = 0f;


            if (Time.time - lastOffsetTime > 1.5f)
            {
                GenerateNewOffset();
            }

            var targetPosition = player.transform.position + offset;

            Vector3 moveDirection = targetPosition - enemy.transform.position;
            moveDirection.y = 0;


            enemy.Move(moveDirection.normalized * enemy.CurrentSpeed);
            enemy.EnemyRotation(playerDirection);

            if (checkDistance <= enemy.CurrentAggroRadius)
            {
                enemy.StateMachine.SwitchState(enemy.AttackingState);
            }
        }

        void GenerateNewOffset()
        {
            var randomPoint = Random.insideUnitCircle.normalized * Random.Range(1f, 1.5f);
            offset = new Vector3(randomPoint.x, 0, randomPoint.y);
            lastOffsetTime = Time.time;
        }

        public override void PhysicsUpdate()
        {
        }
    }
}