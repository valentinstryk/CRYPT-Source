using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace DungeonMaster.Scripts
{
    public class UpgradeManager : MonoBehaviour
    {
        //  public StatUpgrader upgrader;
        public List<StatUpgrader.StatPrefab> upgradableObjects;
        public Image downloadingImage;

        void GetStats()
        {
            StatUpgrader.Stats randomStat =
                (StatUpgrader.Stats)Random.Range(0, Enum.GetValues(typeof(StatUpgrader.Stats)).Length);
        }

        void ShowUpgrades()
        {
            downloadingImage.gameObject.SetActive(true);
            foreach (var u in upgradableObjects) u.prefab.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0;
        }

        void CloseUpgrades()
        {
            downloadingImage.gameObject.SetActive(false);
            foreach (var u in upgradableObjects) u.prefab.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Time.timeScale = 1;
        }

        void OnEnable()
        {
            Portal.NewLevel += ShowUpgrades;
            StatUpgrader.buttonClicked += CloseUpgrades;
        }

        void OnDisable()
        {
            Portal.NewLevel -= ShowUpgrades;
            StatUpgrader.buttonClicked -= CloseUpgrades;
        }
    }
}