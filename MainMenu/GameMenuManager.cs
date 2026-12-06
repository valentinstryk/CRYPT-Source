using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DungeonMaster.Scripts.MainMenu
{
    public class GameMenuManager : MonoBehaviour
    {
        #region Fields

        [Header("PauseMenu")]
        [SerializeField] private Button controlsButton;
        [SerializeField] private Button audioButton;
        [SerializeField] private Button backButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private GameObject pauseMenu;

        [Header("Controls")]
        [SerializeField] private GameObject controlsMenu;
        [SerializeField] private Button backButton1;

        [Header("Audio Menu")]
        [SerializeField] private GameObject audioMenu;
        [SerializeField] private Button backButton2;

        #endregion

        #region UnityMethods

        void Start()
        {
            backButton.onClick.AddListener(ResumeGame);

            controlsButton.onClick.AddListener(ShowControls);

            backButton1.onClick.AddListener(ShowSettingsAgain);

            mainMenuButton.onClick.AddListener(ReturnToMenu);

            audioButton.onClick.AddListener(ShowAudioMenu);

            backButton2.onClick.AddListener(ShowPauseMenuAgain);
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                pauseMenu.SetActive(true);
                Time.timeScale = 0;
            }
        }

        #endregion


        #region PrivateMethods

        private void ResumeGame()
        {
            Time.timeScale = 1;
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
            pauseMenu.SetActive(false);
        }

        private void ShowControls()
        {
            pauseMenu.SetActive(false);
            controlsMenu.SetActive(true);
        }

        private void ShowSettingsAgain()
        {
            controlsMenu.SetActive(false);
            pauseMenu.SetActive(true);
        }

        private void ReturnToMenu()
        {
            Time.timeScale = 1f;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            SceneManager.LoadScene("MainMenu");
        }

        private void ShowAudioMenu()
        {
            pauseMenu.SetActive(false);
            audioMenu.SetActive(true);
        }

        private void ShowPauseMenuAgain()
        {
            audioMenu.SetActive(false);
            pauseMenu.SetActive(true);
        }

        #endregion
    }
}