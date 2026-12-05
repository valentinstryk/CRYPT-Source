using DungeonMaster.Scripts;
using DungeonMaster.Scripts.StateMachine;
using UnityEngine;

public class EnemyBaseState
{
    protected Enemy Enemy;
    public EnemyStateManager Manager;
    protected float CheckDistance;
    protected readonly PlayerController Player;

    public EnemyBaseState(Enemy enemy, EnemyStateManager manager, PlayerController playerController)
    {
        this.Enemy = enemy;
        this.Manager = manager;
        Player = playerController;
    }


    public virtual void EnterState()
    {
    }

    public void EnemyAction()
    {
        if (Enemy.CheckAnimationStatus() || !Enemy.IsAlive || Enemy.Rb.isKinematic)
        {
            Enemy.StopAction();
            return;
        }

        UpdateState();
    }


    protected virtual void UpdateState()
    {
        CheckDistance = Vector3.Distance(Player.transform.position, Enemy.transform.position);
    }

    protected virtual void PhysicsUpdate()
    {
    }
}