using TMPro;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class PlayerCoins : MonoBehaviour
    {
        public int PlayerCoinAmount { get; private set; } = 0;
        public int previousPlayerCoinAmount = 0;
        public TextMeshProUGUI coinText;
        public SoundCollection collection;
        private bool _isFirstCall = true;

        private void Update()
        {
            if (PlayerCoinAmount != previousPlayerCoinAmount)
            {
                previousPlayerCoinAmount = PlayerCoinAmount;
                UpdateUI();
            }
        }


        private void UpdateUI()
        {
            SoundManager.Instance.PlayFxSound(collection.CoinSound);
            coinText.text = PlayerCoinAmount.ToString();
        }


        private void UpdateCoinValue(int value)
        {
            PlayerCoinAmount += value;
        }

        private void UpdateValue(Gun gun)
        {
            if (_isFirstCall)
            {
                _isFirstCall = false;
                return;
            }

            PlayerCoinAmount -= gun.weapon.cost;
            UpdateUI();
        }


        void OnEnable()
        {
            Enemy.OnEnemyDeath += UpdateCoinValue;
            WeaponSwitching.WeaponSwitched += UpdateValue;
        }

        void OnDisable()
        {
            Enemy.OnEnemyDeath -= UpdateCoinValue;
            WeaponSwitching.WeaponSwitched -= UpdateValue;
        }
    }
}