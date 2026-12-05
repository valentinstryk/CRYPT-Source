using System;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public abstract class Attackable : MonoBehaviour
    {
        public static event Action<int> OnPlayerHit;

        protected static void PlayerHit(int damage)
        {
            OnPlayerHit?.Invoke(damage);
        }
    }
}