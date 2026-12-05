using System;
using System.Collections;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class SpellController : MonoBehaviour
    {
        #region Fields

        private Camera _playerCamera;
        private float _nextTimeToFire;
        [SerializeField] private SpellSO currentSpell;
        [SerializeField] private PlayerMagic magic;

        [Header("ShoutSpell")]
        [SerializeField] private bool echoEnabled = false;
        [SerializeField] private float echoDelay = 2f;
        public static event Action<SpellSO> IgnoreManaCost;

        #endregion

        #region UnityMethods

        void Start()
        {
            _playerCamera = Camera.main;
            currentSpell.Init(magic, _playerCamera);
        }
        
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Mouse1) && Time.time > _nextTimeToFire && magic.Mana > 0)
            {
                HandleSpellCast(currentSpell);
            }
        }

        private void OnEnable() => EchoSO.EnableEcho += EnableEcho;
        private void OnDisable() => EchoSO.EnableEcho -= EnableEcho;

        #endregion

        #region PrivateMethods

        private void HandleSpellCast(SpellSO spell)
        {
            if (magic.Mana < spell.ManaCost) return;
            spell.CastSpell();
            if (echoEnabled)
            {
                StartCoroutine(EchoDelay());
                IgnoreManaCost?.Invoke(spell);
            }

            _nextTimeToFire = Time.time + spell.SpellCooldown;
        }

        #endregion

        #region ShoutSpell

        private void EnableEcho()
        {
            echoEnabled = true;
        }

        IEnumerator EchoDelay()
        {
            echoEnabled = false;
            yield return new WaitForSeconds(echoDelay);
            HandleSpellCast(currentSpell);
            echoEnabled = true;
        }

        #endregion
    }
}