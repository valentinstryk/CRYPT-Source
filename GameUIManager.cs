using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonMaster.Scripts
{
    public class GameUIManager : MonoBehaviour
    {
        [Header("BossUI")] [SerializeField] private Slider bossSlider;

        //public TextMeshProUGUI gunInformation;

        [Header("LevelInfo")] public int currentLevelCount = 1;
        [SerializeField] private TextMeshProUGUI curLevelInfo;
        [SerializeField] private Image descend;

        [Header("PlayerUI")] [SerializeField] private GameObject hitIndication;
        [SerializeField] private Slider manaSlider;
        [SerializeField] private TextMeshProUGUI manaText;
        [SerializeField] private Slider healthSlider;
        [SerializeField] private SoundCollection soundCollection;

        [Header("PlayerScore")] [SerializeField]
        private TextMeshProUGUI[] scoresValue;

        [SerializeField] private Image playerScoreImage;
        [SerializeField] private ScoreManager scoreManager;
        [SerializeField] private TextMeshPro[] playerGunInfo;


        public static GameUIManager Instance;

        void Awake()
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

        public void HideBossUI()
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

        public IEnumerator TriggerHitIndicationCoroutine()
        {
            hitIndication.SetActive(true);
            yield return new WaitForSeconds(1);
            hitIndication.SetActive(false);
        }

        public void UpdateLevelInfo()
        {
            currentLevelCount++;
            curLevelInfo.text = currentLevelCount.ToString();
        }

        public void UpdatePlayerMana(int value)
        {
            manaSlider.value = value;
            manaText.text = value.ToString();
        }

        public void UpdatePlayerMaxMana(int value)
        {
            manaSlider.maxValue += value;
        }

        void UpdatePlayerHealth(int value)
        {
            healthSlider.value = value;
            healthSlider.GetComponentInChildren<TextMeshProUGUI>().text = value.ToString();
        }

        void UpdatePlayerMaxHealth(int value)
        {
            healthSlider.maxValue += value;
        }

        void ShowPlayerDeathScreen()
        {
            Time.timeScale = 0f;
        }

        public void ShowDescend()
        {
            StartCoroutine(DescendRoutine());
        }

        public void ShowPlayerScore()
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

        IEnumerator DescendRoutine()
        {
            SoundManager.Instance.PlayFxSound(soundCollection.DescendSound);
            descend.gameObject.SetActive(true);
            yield return new WaitForSeconds(0.65f);
            descend.gameObject.SetActive(false);
        }

        void ShowWeaponInfo(Gun gun)
        {
            for (int i = 0; i < playerGunInfo.Length; i++)
            {
                playerGunInfo[0].text = gun.weapon.damage.ToString();
                playerGunInfo[1].text = gun.weapon.critChance.ToString();
                playerGunInfo[2].text = gun.weapon.cost.ToString();
            }
        }

        void OnEnable()
        {
            Portal.NewLevel += HideBossUI;
            Portal.NewLevel += UpdateLevelInfo;
            PlayerHealth.PlayerHealthChanged += UpdatePlayerHealth;

            HealthUp.PlayerMaxHealthIncreased += UpdatePlayerMaxHealth;
            ManaUp.PlayerMaxManaIncreased += UpdatePlayerMaxMana;

            UpgradeManager.UpgradeClosed += ShowDescend;
            PlayerDeath.PlayerDeathEvent += ShowPlayerScore;
            WeaponSwitching.WeaponSwitched += ShowWeaponInfo;
        }

        void OnDisable()
        {
            Portal.NewLevel -= HideBossUI;
            Portal.NewLevel -= UpdateLevelInfo;
            PlayerHealth.PlayerHealthChanged -= UpdatePlayerHealth;

            HealthUp.PlayerMaxHealthIncreased -= UpdatePlayerMaxHealth;
            ManaUp.PlayerMaxManaIncreased -= UpdatePlayerMaxMana;

            UpgradeManager.UpgradeClosed -= ShowDescend;
            PlayerDeath.PlayerDeathEvent -= ShowPlayerScore;
            WeaponSwitching.WeaponSwitched -= ShowWeaponInfo;
        }
    }
}