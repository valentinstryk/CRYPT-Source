using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DungeonMaster.Scripts
{
    public class Restart : MonoBehaviour
    {
        public Button restartBtn;


        private void Start()
        {
            restartBtn.onClick.AddListener(RestartAll);
        }

        private static void RestartAll()
        {
            Time.timeScale = 1;
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}