using System;
using System.Collections;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class PlayerMagic : MonoBehaviour
    {
        public MagicMissile magicMissile;
        public Transform magicMissileTransform;
        public Camera playerCamera;
        private float nextTimeToFire;
        private float cooldownWindow = 2f;
        public int mana;
        public int maxMana = 100;
        public GameObject shoutEffect;
        public Transform shoutEffectParent;
        public bool echoEnabled = false;
        [SerializeField] private float echoDelay = 2f;

        public static event Action SpellUsed;

        void Awake()
        {
            mana = maxMana;
            GameUIManager.Instance.UpdatePlayerMana(mana);
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Mouse1) && Time.time > nextTimeToFire && mana > 0)
            {
                ShoutSpell();
                SpellUsed?.Invoke();
            }
        }

        public void ShoutSpell()
        {
            if (mana < 20) return;
            CastSpell();
            if (echoEnabled)
            {
                StartCoroutine(EchoDelay());
            }

            nextTimeToFire = Time.time + cooldownWindow;
            mana -= 20;

            GameUIManager.Instance.UpdatePlayerMana(mana);
        }

        void CastSpell()
        {
            var shootingDirection = CalculateDirection().normalized;

            var tempMissile = Instantiate(magicMissile, magicMissileTransform.position, Quaternion.identity,
                magicMissileTransform);
            tempMissile.GetComponent<Rigidbody>().AddForce(shootingDirection * 1000, ForceMode.Impulse);

            var magicEffect = Instantiate(shoutEffect, tempMissile.transform.position, Quaternion.identity,
                tempMissile.transform);

            SoundManager.Instance.PlayFxSound(SoundManager.Instance.SoundCollection.ShoutSound);
        }

        Vector3 CalculateDirection()
        {
            Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 9));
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

        void SwitchEchoStatus()
        {
            echoEnabled = !echoEnabled;
        }

        void RestoreMana(object sender, int value)
        {
            if (sender is ManaPickUp)
            {
                mana += value;
                mana = Mathf.Clamp(mana, 0, maxMana);
                GameUIManager.Instance.UpdatePlayerMana(mana);
            }
        }

        void UpdateMaxMana(int value)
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