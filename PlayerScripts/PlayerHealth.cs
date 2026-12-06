using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonMaster.Scripts
{
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private int hp;
        [SerializeField] private int maxHp = 6;
        [SerializeField] private bool isImmunity;
        [SerializeField] private float immunityDuration;
        private bool _eventCalled = false;


        public static event Action<int> PlayerHealthChanged;
        public static event Action PlayerDied;

        private void Awake()
        {
            hp = maxHp;
        }


        private void PlayerGetDamage(int damage)
        {
            if (isImmunity) return;
            hp -= damage;
            hp = Mathf.Clamp(hp, 0, maxHp);
            PlayerHealthChanged?.Invoke(hp);
            GameUIManager.Instance.TriggerHitIndication();
            SetImmunity();
            PlayerHitSound();
            if (hp <= 0)
            {
                if (_eventCalled) return;
                PlayerDied?.Invoke();
                _eventCalled = true;
            }
        }
 
        private void IncreasePlayerHealth(int value)
        {
            maxHp += value;
        }

        private IEnumerator PlayerGetImmunity()
        {
            isImmunity = true;
            yield return new WaitForSeconds(immunityDuration);
            isImmunity = false;
        }


        private void SetImmunity(float value)
        {
            StartCoroutine(PlayerGetImmunity());
        }

        private void SetImmunity()
        {
            StartCoroutine(PlayerGetImmunity());
        }


        private void HealHp(object sender, int value)
        {
            if (sender is HealPickUp)
            {
                hp += value;
                hp = Mathf.Clamp(hp, 0, maxHp);
                GameUIManager.Instance.TriggerHitIndication();
                PlayerHealthChanged?.Invoke(hp);
            }
        }

        private void PlayerHitSound()
        {
            SoundManager.Instance.PlayFxSound(SoundManager.Instance.SoundCollection.MeleeAttack);
        }

        void OnEnable()
        {
            PlayerDash.PlayerDashed += SetImmunity;
            Attackable.OnPlayerHit += PlayerGetDamage;
            HealthUp.PlayerMaxHealthIncreased += IncreasePlayerHealth;
            HealPickUp.BonusApplied += HealHp;
        }

        void OnDisable()
        {
            PlayerDash.PlayerDashed -= SetImmunity;
            Attackable.OnPlayerHit -= PlayerGetDamage;
            HealthUp.PlayerMaxHealthIncreased -= IncreasePlayerHealth;
            HealPickUp.BonusApplied -= HealHp;
        }
    }
}