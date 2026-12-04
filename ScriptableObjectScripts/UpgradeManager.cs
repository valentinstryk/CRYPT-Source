using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace DungeonMaster.Scripts
{
    public class UpgradeManager : MonoBehaviour
    {
        //  public StatUpgrader upgrader;
        public UpgradeDataSO upgradableObjects;
        public Image downloadingImage;
        public HashSet<UpgradeSO> activeUpgrades = new HashSet<UpgradeSO>();
        public List<UpgradeSO> activeUpgradesIndex = new List<UpgradeSO>();
        public List<UpgradeSO> inActiveUpgrades = new List<UpgradeSO>();
        public UpgradeCards[] buttons;
        public PlayerController playerController;
        public bool upgradeSelected;
        public GameObject statWindow;
        private Dictionary<UpgradeSO, int> particularUpgradeCount = new Dictionary<UpgradeSO, int>();
        public static event Action upgradeApplied;
        public static event Action UpgradeClosed;


        void GetStats()
        {
            int maxChoice = 0;
            activeUpgrades.Clear();
            activeUpgradesIndex.Clear();
            CheckStatsMaxValue();
            {
                while (maxChoice != 3 || inActiveUpgrades.Count == upgradableObjects.allUpgrades.Count)
                {
                    var randomValue = Random.Range(0, upgradableObjects.allUpgrades.Count);
                    if (inActiveUpgrades.Count != 0)
                    {
                        if (inActiveUpgrades.Contains(upgradableObjects.allUpgrades[randomValue])) continue;
                    }

                    if (!activeUpgrades.Add(upgradableObjects.allUpgrades[randomValue])) continue;

                    var d = upgradableObjects.allUpgrades[randomValue];
                    maxChoice++;
                }
            }

            foreach (var i in activeUpgrades)
            {
                activeUpgradesIndex.Add(i);
            }
        }

        void CheckStatsMaxValue()
        {
            for (int i = 0; i < upgradableObjects.allUpgrades.Count; i++)
            {
                if (particularUpgradeCount.TryGetValue(upgradableObjects.allUpgrades[i], out int value) &&
                    value == upgradableObjects.allUpgrades[i].MaxStacks)
                {
                    if (inActiveUpgrades.Contains(upgradableObjects.allUpgrades[i])) continue;
                    inActiveUpgrades.Add(upgradableObjects.allUpgrades[i]);
                }
            }
        }


        void ShowUpgrades()
        {
            GetStats();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0;
            for (int i = 0; i < activeUpgradesIndex.Count; i++)
            {
                if (upgradeSelected) break;
                statWindow.SetActive(true);
                buttons[i].GetComponent<Button>().image.sprite = activeUpgradesIndex[i].ButtonIcon;
                buttons[i].gameObject.SetActive(true);
                buttons[i].transform.GetChild(2).GetComponent<Image>().sprite = activeUpgradesIndex[i].UpgradeIcon;
                TextMeshProUGUI[] components = buttons[i].GetComponentsInChildren<TextMeshProUGUI>();
                components[1].text = activeUpgradesIndex[i].UpgradeName;
                components[0].text = activeUpgradesIndex[i].UpgradeDescription;
                buttons[i].currentUpgrade = activeUpgradesIndex[i];
            }

            ApplyUpgrade();
        }

        void CloseUpgrades()
        {
            statWindow.SetActive(false);
            foreach (var b in buttons)
            {
                b.gameObject.SetActive(false);
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Time.timeScale = 1;
            UpgradeClosed?.Invoke();
        }

        void ApplyUpgrade()
        {
            int tempCount = 1;
            foreach (var b in buttons)
            {
                b.GetComponent<Button>().onClick.RemoveAllListeners();
                b.GetComponent<Button>().onClick.AddListener(() =>
                {
                    b.currentUpgrade.Apply(playerController);
                    if (!particularUpgradeCount.TryAdd(b.currentUpgrade, tempCount))
                        particularUpgradeCount[b.currentUpgrade] += tempCount;

                    upgradeApplied?.Invoke();
                });
            }
        }


        void OnEnable()
        {
            Portal.NewLevel += ShowUpgrades;
            upgradeApplied += CloseUpgrades;
        }

        void OnDisable()
        {
            Portal.NewLevel -= ShowUpgrades;
            upgradeApplied -= CloseUpgrades;
        }
    }
}