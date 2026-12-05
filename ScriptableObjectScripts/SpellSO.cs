using System;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public abstract class SpellSO : ScriptableObject
    {
        [SerializeField] protected string spellName;
        [SerializeField] protected string description;
        [SerializeField] protected int manaCost;
        [SerializeField] protected int damage;
        [SerializeField] protected int range;
        [SerializeField] protected bool inflictsDamage;
        [SerializeField] private float spellCooldown;

        public string SpellName => spellName;
        public string Description => description;
        public int ManaCost => manaCost;
        public int Damage => damage;
        public int Range => range;
        public bool InflictsDamage => inflictsDamage;
        public float SpellCooldown => spellCooldown;

        public static Action<SpellSO> SpellCasted;
        public abstract void CastSpell();

        public abstract void Init(PlayerMagic player, Camera camera);
    }
}