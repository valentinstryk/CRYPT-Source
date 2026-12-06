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
        [SerializeField] private UpgradeDataSO upgradableObjects;
        private readonly HashSet<UpgradeSO> _activeUpgrades = new HashSet<UpgradeSO>();
        private readonly List<UpgradeSO> _activeUpgradesIndex = new List<UpgradeSO>();
        private readonly List<UpgradeSO> _inActiveUpgrades = new List<UpgradeSO>();
        private readonly Dictionary<UpgradeSO, int> _particularUpgradeCount = new Dictionary<UpgradeSO, int>();
        [SerializeField] private UpgradeCards[] buttons;
        private PlayerController _playerController;
        private bool _upgradeSelected;
        [SerializeField] private GameObject statWindow;
        public static event Action UpgradeApplied;
        public static event Action UpgradeClosed;

        private void Awake()
        {
            _playerController = FindFirstObjectByType<PlayerController>();
        }

        private void GetStats()
        {
            CheckStatsMaxValue();
            int maxChoice = upgradableObjects.allUpgrades.Count - _inActiveUpgrades.Count;
            maxChoice = Mathf.Clamp(maxChoice, 0, 3);
            int integer = 0;
            _activeUpgrades.Clear();
            _activeUpgradesIndex.Clear();
            {
                if (maxChoice == 0) return;
                while (integer != maxChoice)
                {
                    var randomValue = Random.Range(0, upgradableObjects.allUpgrades.Count);
                    if (_inActiveUpgrades.Count != 0)
                    {
                        if (_inActiveUpgrades.Contains(upgradableObjects.allUpgrades[randomValue])) continue;
                    }

                    if (!_activeUpgrades.Add(upgradableObjects.allUpgrades[randomValue])) continue;


                    var d = upgradableObjects.allUpgrades[randomValue];
                    integer++;
                }
            }

            foreach (var i in _activeUpgrades)
            {
                _activeUpgradesIndex.Add(i);
            }
        }

        private void CheckStatsMaxValue()
        {
            for (int i = 0; i < upgradableObjects.allUpgrades.Count; i++)
            {
                if (_particularUpgradeCount.TryGetValue(upgradableObjects.allUpgrades[i], out int value) &&
                    value == upgradableObjects.allUpgrades[i].MaxStacks)
                {
                    if (_inActiveUpgrades.Contains(upgradableObjects.allUpgrades[i])) continue;
                    _inActiveUpgrades.Add(upgradableObjects.allUpgrades[i]);
                }
            }
        }


        private void ShowUpgrades()
        {
            GetStats();
            if (_activeUpgradesIndex.Count == 0) return;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0;
            for (int i = 0; i < _activeUpgradesIndex.Count; i++)
            {
                if (_upgradeSelected) break;
                statWindow.SetActive(true);
                buttons[i].GetComponent<Button>().image.sprite = _activeUpgradesIndex[i].ButtonIcon;
                buttons[i].gameObject.SetActive(true);
                buttons[i].transform.GetChild(2).GetComponent<Image>().sprite = _activeUpgradesIndex[i].UpgradeIcon;
                TextMeshProUGUI[] components = buttons[i].GetComponentsInChildren<TextMeshProUGUI>();
                components[1].text = _activeUpgradesIndex[i].UpgradeName;
                components[0].text = _activeUpgradesIndex[i].UpgradeDescription;
                buttons[i].currentUpgrade = _activeUpgradesIndex[i];
            }

            ApplyUpgrade();
        }

        private void CloseUpgrades()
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

        private void ApplyUpgrade()
        {
            int tempCount = 1;
            foreach (var b in buttons)
            {
                b.GetComponent<Button>().onClick.RemoveAllListeners();
                b.GetComponent<Button>().onClick.AddListener(() =>
                {
                    b.currentUpgrade.Apply(_playerController);
                    if (!_particularUpgradeCount.TryAdd(b.currentUpgrade, tempCount))
                        _particularUpgradeCount[b.currentUpgrade] += tempCount;

                    UpgradeApplied?.Invoke();
                });
            }
        }


        private void OnEnable()
        {
            Portal.NewLevel += ShowUpgrades;
            UpgradeApplied += CloseUpgrades;
        }

        private void OnDisable()
        {
            Portal.NewLevel -= ShowUpgrades;
            UpgradeApplied -= CloseUpgrades;
        }
    }
}