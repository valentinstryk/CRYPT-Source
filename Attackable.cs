using System;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public abstract class Attackable : MonoBehaviour
    {
        public static event Action<int> OnPlayerHit;

        public void PlayerHit(int damage)
        {
            OnPlayerHit?.Invoke(damage);
        }
    }
}