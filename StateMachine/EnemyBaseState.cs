using DungeonMaster.Scripts;
using DungeonMaster.Scripts.StateMachine;
using UnityEngine;

public class EnemyBaseState
{
    public Enemy enemy;
    public EnemyStateManager manager;
    protected float checkDistance;
    protected PlayerController Player;

    public EnemyBaseState(Enemy enemy, EnemyStateManager manager, PlayerController playerController)
    {
        this.enemy = enemy;
        this.manager = manager;
        Player = playerController;
    }


    public virtual void EnterState()
    {
    }

    public void EnemyAction()
    {
        if (enemy.CheckAnimationStatus() || !enemy.IsAlive || enemy.Rb.isKinematic)
        {
            enemy.StopAction();
            return;
        }

        UpdateState();
    }


    public virtual void UpdateState()
    {
        checkDistance = Vector3.Distance(Player.transform.position, enemy.transform.position);
    }

    public virtual void PhysicsUpdate()
    {
    }
}