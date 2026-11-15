using UnityEngine;

namespace DungeonMaster.Scripts.StateMachine
{
    public class EnemyAttackingState : EnemyBaseState
    {
        private PlayerMovement _playerMovement;
        private bool _isAttacked;
        private float nextTimeToAttack;

        public EnemyAttackingState(Enemy enemy, EnemyStateManager manager) : base(enemy, manager)
        {
            _playerMovement = GameObject.FindFirstObjectByType<PlayerMovement>();
        }

        public override void EnterState()
        {
        }

        public override void UpdateState()
        {
            enemy.EnemyRotation((_playerMovement.transform.position - enemy.transform.position).normalized);
            var checkDistance = Vector3.Distance(enemy.transform.position, _playerMovement.transform.position);
            if (checkDistance > enemy.aggroRadius)
            {
                enemy.StateMachine.SwitchState(enemy.ChaseState);
            }

            else if (Time.time > nextTimeToAttack && checkDistance <= enemy.aggroRadius)
            {
                var playerPos = (_playerMovement.transform.position - enemy.transform.position).normalized;
                enemy.MoveToPlayer(Vector3.zero);
                enemy.animator.SetTrigger("Damage");
                enemy.Attack();
                enemy.EnemyRotation(playerPos);
                Debug.Log(enemy.playerHealth._hp);
                nextTimeToAttack = Time.time + enemy.attackCooldown;
            }
        }

        public override void PhysicsUpdate()
        {
        }
    }
}