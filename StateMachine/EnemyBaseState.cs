using DungeonMaster.Scripts;
using DungeonMaster.Scripts.StateMachine;
using UnityEngine;

public class EnemyBaseState
{
    public Enemy enemy;
    public EnemyStateManager manager;

    public EnemyBaseState(Enemy enemy, EnemyStateManager manager)
    {
        this.enemy = enemy;
        this.manager = manager;
    }


    public virtual void EnterState()
    {
    }

    public virtual void UpdateState()
    {
    }

    public virtual void PhysicsUpdate()
    {
    }
}