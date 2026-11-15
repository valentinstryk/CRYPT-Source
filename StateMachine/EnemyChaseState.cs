using UnityEngine;

namespace DungeonMaster.Scripts.StateMachine
{
    public class EnemyChaseState : EnemyBaseState
    {
        public PlayerMovement player;
        private Vector3 _startPos;
        public Vector3 offset;
        public float lastOffsetTime;

        public EnemyChaseState(Enemy enemy, EnemyStateManager manager) : base(enemy, manager)
        {
            player = GameObject.FindFirstObjectByType<PlayerMovement>();
        }

        public override void EnterState()
        {
            _startPos = player.transform.position;
            Debug.Log("Hello From Chase State");
        }

        public override void UpdateState()
        {
            if (enemy.CheckAnimationStatus() || !enemy.isAlive) return;


            var playerDirection = player.transform.position - enemy.transform.position;

            playerDirection.y = 0f;

            enemy.EnemyRotation(playerDirection);


            if (Time.time - lastOffsetTime > 1.5f)
            {
                GenerateNewOffset();
            }

            var targetPosition = player.transform.position + offset;

            Vector3 moveDirection = targetPosition - enemy.transform.position;
            moveDirection.y = 0;


            if (enemy.isBoss)
            {
                enemy.MoveToPlayer(playerDirection.normalized * enemy.Speed);
            }

            else
            {
                enemy.MoveToPlayer(moveDirection.normalized * enemy.Speed);
            }

            var checkDistance = Vector3.Distance(enemy.transform.position, player.transform.position);
            if (checkDistance <= enemy.aggroRadius)
            {
                Debug.Log("Я в зоне удара");
                enemy.StateMachine.SwitchState(enemy.AttackingState);
            }
        }

        void GenerateNewOffset()
        {
            var randomPoint = Random.insideUnitCircle.normalized * Random.Range(1f, 3f);
            offset = new Vector3(randomPoint.x, 0, randomPoint.y);
            lastOffsetTime = Time.time;
        }

        public override void PhysicsUpdate()
        {
        }
    }
}