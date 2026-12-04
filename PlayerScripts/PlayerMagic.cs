using System;
using System.Collections;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class PlayerMagic : MonoBehaviour
    {
        [SerializeField] private MagicMissile magicMissile;
        [SerializeField] private Transform magicMissileTransform;
        [SerializeField] private float spellCooldown = 2f;
        private Camera _playerCamera;
        private float _nextTimeToFire;
        private int _mana;
        [SerializeField] private int maxMana = 100;
        [SerializeField] private GameObject shoutEffect;

        [SerializeField] private bool echoEnabled = false;
        [SerializeField] private float echoDelay = 2f;

        public static event Action SpellUsed;

        private void sAwake()
        {
            _mana = maxMana;
            GameUIManager.Instance.UpdatePlayerMana(_mana);
            _playerCamera = Camera.main;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Mouse1) && Time.time > _nextTimeToFire && _mana > 0)
            {
                ShoutSpell();
                SpellUsed?.Invoke();
            }
        }

        private void ShoutSpell()
        {
            if (_mana < 20) return;
            CastSpell();
            if (echoEnabled)
            {
                StartCoroutine(EchoDelay());
            }

            _nextTimeToFire = Time.time + spellCooldown;
            _mana -= 20;

            GameUIManager.Instance.UpdatePlayerMana(_mana);
        }

        private void CastSpell()
        {
            var shootingDirection = CalculateDirection().normalized;

            var tempMissile = Instantiate(magicMissile, magicMissileTransform.position, Quaternion.identity,
                magicMissileTransform);
            tempMissile.GetComponent<Rigidbody>().AddForce(shootingDirection * 1000, ForceMode.Impulse);

            var magicEffect = Instantiate(shoutEffect, tempMissile.transform.position, Quaternion.identity,
                tempMissile.transform);

            SoundManager.Instance.PlayFxSound(SoundManager.Instance.SoundCollection.ShoutSound);
        }

        private Vector3 CalculateDirection()
        {
            Ray ray = _playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 9));
            Vector3 targetPoint;
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                targetPoint = hit.point;
            }
            else
            {
                targetPoint = ray.GetPoint(100);
            }

            Vector3 direction = targetPoint - magicMissileTransform.position;
            return direction;
        }

        IEnumerator EchoDelay()
        {
            yield return new WaitForSeconds(echoDelay);
            CastSpell();
        }

        private void SwitchEchoStatus()
        {
            echoEnabled = !echoEnabled;
        }

        private void RestoreMana(object sender, int value)
        {
            if (sender is ManaPickUp)
            {
                _mana += value;
                _mana = Mathf.Clamp(_mana, 0, maxMana);
                GameUIManager.Instance.UpdatePlayerMana(_mana);
            }
        }

        private void UpdateMaxMana(int value)
        {
            maxMana += value;
        }

        void OnEnable()
        {
            EchoSO.EnableEcho += SwitchEchoStatus;
            ManaUp.PlayerMaxManaIncreased += UpdateMaxMana;
            ManaPickUp.BonusApplied += RestoreMana;
        }

        void OnDisable()
        {
            EchoSO.EnableEcho -= SwitchEchoStatus;
            ManaUp.PlayerMaxManaIncreased -= UpdateMaxMana;
            ManaPickUp.BonusApplied -= RestoreMana;
        }
    }
}