using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonMaster.Scripts
{
    public class GameUIManager : MonoBehaviour
    {
        [Header("BossUI")]
        [SerializeField] private Slider bossSlider;

        [Header("LevelInfo")]
        public int currentLevelCount = 1;
        [SerializeField] private TextMeshProUGUI curLevelInfo;
        [SerializeField] private Image descend;

        [Header("PlayerUI")] [SerializeField]
        private GameObject hitIndication;
        [SerializeField] private Slider manaSlider;
        [SerializeField] private TextMeshProUGUI manaText;
        [SerializeField] private Slider healthSlider;
        [SerializeField] private SoundCollection soundCollection;
        [SerializeField] private TextMeshProUGUI staminaText;
        [SerializeField] private Slider staminaSlider;

        [Header("PlayerScore")]
        [SerializeField] private TextMeshProUGUI[] scoresValue;
        [SerializeField] private Image playerScoreImage;
        [SerializeField] private ScoreManager scoreManager;

        [Header("GunUI")]
        [SerializeField] private TextMeshPro[] playerGunInfo;
        [SerializeField] private GameObject gunAttributes;


        public static GameUIManager Instance;

        private void Awake()
        {
            Instance = this;
        }

        public void SetBossValue(int value)
        {
            bossSlider.maxValue = value;
            bossSlider.value = value;
        }

        public void ShowBossUI()
        {
            bossSlider.gameObject.SetActive(true);
        }

        private void HideBossUI()
        {
            bossSlider.gameObject.SetActive(false);
        }

        public void UpdateBossUI(int value)
        {
            bossSlider.value = value;
        }

        public void TriggerHitIndication()
        {
            StartCoroutine(TriggerHitIndicationCoroutine());
        }

        public void ShowItemDescription(TextMeshPro text, int value)
        {
            text.gameObject.SetActive(true);
            text.text = value.ToString();
        }

        private IEnumerator TriggerHitIndicationCoroutine()
        {
            hitIndication.SetActive(true);
            yield return new WaitForSeconds(1);
            hitIndication.SetActive(false);
        }

        private void UpdateLevelInfo()
        {
            currentLevelCount++;
            curLevelInfo.text = currentLevelCount.ToString();
        }

        public void UpdatePlayerMana(int value)
        {
            manaSlider.value = value;
            manaText.text = value.ToString();
        }

        private void UpdatePlayerMaxMana(int value)
        {
            manaSlider.maxValue += value;
        }

        private void UpdatePlayerHealth(int value)
        {
            healthSlider.value = value;
            healthSlider.GetComponentInChildren<TextMeshProUGUI>().text = value.ToString();
        }

        private void UpdatePlayerMaxHealth(int value)
        {
            healthSlider.maxValue += value;
        }


        public void UpdatePlayerStamina(float value)
        {
            staminaSlider.value = value;
            staminaText.text = staminaSlider.value.ToString();
        }

        private void ShowDescend()
        {
            StartCoroutine(DescendRoutine());
        }

        private void ShowPlayerScore()
        {
            playerScoreImage.gameObject.SetActive(true);
            for (int i = 0; i < scoresValue.Length; i++)
            {
                scoresValue[0].text = currentLevelCount.ToString();
                scoresValue[1].text = $"{scoreManager.MinutesCount:0}:{scoreManager.SecondsCount:00}";
                scoresValue[2].text = scoreManager.KillsCount.ToString();
                scoresValue[3].text = scoreManager.DamageCount.ToString();
                scoresValue[4].text = scoreManager.CoinsAmount.ToString();
                scoresValue[5].text = scoreManager.SpellsUsed.ToString();
                scoresValue[6].text = scoreManager.WeaponFound.ToString();
            }

            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 0;
        }

        private IEnumerator DescendRoutine()
        {
            SoundManager.Instance.PlayFxSound(soundCollection.DescendSound);
            descend.gameObject.SetActive(true);
            yield return new WaitForSeconds(0.65f);
            descend.gameObject.SetActive(false);
        }

       private void ShowWeaponInfo(Gun gun)
        {
            for (int i = 0; i < playerGunInfo.Length; i++)
            {
                playerGunInfo[0].text = gun.weapon.damage.ToString();
                playerGunInfo[1].text = gun.weapon.critChance.ToString();
                playerGunInfo[2].text = gun.weapon.cost.ToString();
            }
        }

        private void ShowWeaponAttributes(bool flag)
        {
            gunAttributes.SetActive(flag);
        }

        private void OnEnable()
        {
            Portal.NewLevel += HideBossUI;
            Portal.NewLevel += UpdateLevelInfo;
            PlayerHealth.PlayerHealthChanged += UpdatePlayerHealth;

            HealthUp.PlayerMaxHealthIncreased += UpdatePlayerMaxHealth;
            ManaUp.PlayerMaxManaIncreased += UpdatePlayerMaxMana;

            UpgradeManager.UpgradeClosed += ShowDescend;
            PlayerDeath.PlayerDeathEvent += ShowPlayerScore;
            WeaponSwitching.WeaponSwitched += ShowWeaponInfo;

            Gun.Inspect += ShowWeaponAttributes;
        }

        private void OnDisable()
        {
            Portal.NewLevel -= HideBossUI;
            Portal.NewLevel -= UpdateLevelInfo;
            PlayerHealth.PlayerHealthChanged -= UpdatePlayerHealth;

            HealthUp.PlayerMaxHealthIncreased -= UpdatePlayerMaxHealth;
            ManaUp.PlayerMaxManaIncreased -= UpdatePlayerMaxMana;

            UpgradeManager.UpgradeClosed -= ShowDescend;
            PlayerDeath.PlayerDeathEvent -= ShowPlayerScore;
            WeaponSwitching.WeaponSwitched -= ShowWeaponInfo;

            Gun.Inspect -= ShowWeaponAttributes;
        }
    }
}