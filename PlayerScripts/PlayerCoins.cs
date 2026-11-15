using TMPro;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class PlayerCoins : MonoBehaviour
    {
        public int playerCoinAmount = 0;
        public int previousPlayerCoinAmount = 0;
        public TextMeshProUGUI coinText;
        public SoundCollection collection;

        void Update()
        {
            if (playerCoinAmount != previousPlayerCoinAmount)
            {
                previousPlayerCoinAmount = playerCoinAmount;
                Debug.Log("playerCoinAmount: " + playerCoinAmount);
                UpdateUI();
            }
        }

        void UpdateUI()
        {
            SoundManager.Instance.PlayFxSound(collection.sounds[5], 1f);
            coinText.text = playerCoinAmount.ToString();
        }
    }
}