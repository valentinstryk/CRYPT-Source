using System;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class ScoreManager : MonoBehaviour
    {
        public float SecondsCount { get; private set; }
        public float MinutesCount { get; private set; }
        public int KillsCount { get; private set; }
        public int DamageCount { get; private set; }
        public int CoinsAmount { get; private set; }
        public int SpellsUsed { get; private set; }
        public int WeaponFound { get; private set; }


        private Action<int> _handler;
        private Action<Gun> _gunHandler;

        protected void Awake()
        {
            _handler = _ => CountKills();
            _gunHandler = _ => CountWeapons();
        }

        void CountKills()
        {
            KillsCount++;
        }

        protected void Update()
        {
            CountTime();
        }

        void CountTime()
        {
            SecondsCount += Time.deltaTime;
            if (SecondsCount >= 60)
            {
                MinutesCount++;
                SecondsCount = 0;
            }
        }

        void CountDamage(int value)
        {
            DamageCount += value;
        }

        void CountCoins(int value)
        {
            CoinsAmount += value;
        }

        void CountSpells(SpellSO spell)
        {
            SpellsUsed++;
        }

        void CountWeapons()
        {
            WeaponFound++;
        }

        void OnEnable()
        {
            Enemy.OnEnemyDeath += _handler;
            Enemy.OnEnemyDeath += CountCoins;
            Enemy.EnemyHit += CountDamage;
            SpellSO.SpellCasted += CountSpells;
            WeaponSwitching.WeaponSwitched += _gunHandler;
        }

        void OnDisable()
        {
            Enemy.OnEnemyDeath -= _handler;
            Enemy.OnEnemyDeath -= CountCoins;
            Enemy.EnemyHit -= CountDamage;
            SpellSO.SpellCasted -= CountSpells;
            WeaponSwitching.WeaponSwitched -= _gunHandler;
        }
    }
}