using System;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class ScoreManager : MonoBehaviour
    {
        // private int _floorsCount;
        private float _secondsCount;
        private float _minuteCount;
        private int _killsCount;
        private int _damageCount;
        private int _coinsAmount;
        private int _spellsUsed;
        private int _weaponFound;

        public float SecondsCount => _secondsCount;
        public float MinutesCount => _minuteCount;
        public int KillsCount => _killsCount;
        public int DamageCount => _damageCount;
        public int CoinsAmount => _coinsAmount;
        public int SpellsUsed => _spellsUsed;
        public int WeaponFound => _weaponFound;


        private Action<int> _handler;
        private Action<Gun> _gunHandler;

        protected void Awake()
        {
            _handler = _ => CountKills();
            _gunHandler = _ => CountWeapons();
        }

        void CountKills()
        {
            _killsCount++;
        }

        protected void Update()
        {
            CountTime();
        }

        void CountTime()
        {
            _secondsCount += Time.deltaTime;
            if (_secondsCount >= 60)
            {
                _minuteCount++;
                _secondsCount = 0;
            }
        }

        void CountDamage(int value)
        {
            _damageCount += value;
        }

        void CountCoins(int value)
        {
            _coinsAmount += value;
        }

        void CountSpells()
        {
            _spellsUsed++;
        }

        void CountWeapons()
        {
            _weaponFound++;
        }

        void OnEnable()
        {
            Enemy.OnEnemyDeath += _handler;
            Enemy.OnEnemyDeath += CountCoins;
            Enemy.EnemyHit += CountDamage;
            PlayerMagic.SpellUsed += CountSpells;
            WeaponSwitching.WeaponSwitched += _gunHandler;
        }

        void OnDisable()
        {
            Enemy.OnEnemyDeath -= _handler;
            Enemy.OnEnemyDeath -= CountCoins;
            Enemy.EnemyHit -= CountDamage;
            PlayerMagic.SpellUsed -= CountSpells;
            WeaponSwitching.WeaponSwitched -= _gunHandler;
        }
    }
}