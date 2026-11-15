using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonMaster.Scripts
{
    public class GameUIManager : MonoBehaviour
    {
        public Slider bossSlider;
        public TextMeshProUGUI gunInformation;
        public static GameUIManager Instance;
        public GameObject HitIndication;
        public TextMeshProUGUI curLevelInfo;
        public Slider manaSlider;
        public TextMeshProUGUI manaText;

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
            HitIndication.SetActive(true);
            StartCoroutine(TriggerHitIndicationCoroutine());
        }

        public void ShowItemDescription(TextMeshPro text, int value)
        {
             text.gameObject.SetActive(true);
             text.text = value.ToString();
        }
        
        public IEnumerator TriggerHitIndicationCoroutine()
        {
            yield return new WaitForSeconds(1);
            HitIndication.SetActive(false);
        }

        public void UpdateLevelInfo(string text)
        {
            curLevelInfo.text = text;
        }

        public void UpdatePlayerManaInfo(int value)
        {
            manaSlider.value = value;
            manaText.text = value.ToString();
        }

        void OnEnable() => Portal.NewLevel += HideBossUI;
        void OnDisable() => Portal.NewLevel -= HideBossUI;
    }
}