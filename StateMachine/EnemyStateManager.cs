using UnityEngine;

namespace DungeonMaster.Scripts.StateMachine
{
    public class EnemyStateManager : MonoBehaviour
    {

        public EnemyBaseState CurrentEnemyState { get; set; }

    public void Initialize(EnemyBaseState state)
        {
            CurrentEnemyState = state;
            CurrentEnemyState.EnterState();
        }

        public void SwitchState(EnemyBaseState state)
        {
            CurrentEnemyState = state;
            CurrentEnemyState.EnterState();
        }

    }
}