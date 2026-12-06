using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    #region Fields

    [Header("MainMenu")]
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private Button startButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;

    [Header("Settings")]
    [SerializeField] private Button audioButton;
    [SerializeField] private Button controlsButton;
    [SerializeField] private Button backButton;
    [SerializeField] private GameObject settingsMenu;

    [Header("Controls")]
    [SerializeField] private GameObject controlsMenu;
    [SerializeField] private Button backButton1;

    [Header("Audio")]
    [SerializeField] private GameObject audioMenu;
    [SerializeField] private Button backButton2;

    #endregion

    #region UnityMethods

    void Start()
    {
        startButton.onClick.AddListener(StartGame);

        settingsButton.onClick.AddListener(ShowSettings);

        backButton.onClick.AddListener(ShowMenu);

        controlsButton.onClick.AddListener(ShowControls);

        backButton1.onClick.AddListener(ShowSettingsAgain);

        quitButton.onClick.AddListener(QuitFromGame);
    }

    #endregion

    #region PrivateMethods

    private void ShowSettings()
    {
        mainMenu.SetActive(false);
        settingsMenu.SetActive(true);
    }

    private void ShowMenu()
    {
        mainMenu.SetActive(true);
        settingsMenu.SetActive(false);
    }

    private void ShowControls()
    {
        settingsMenu.SetActive(false);
        controlsMenu.SetActive(true);
    }

    private void ShowSettingsAgain()
    {
        controlsMenu.SetActive(false);
        settingsMenu.SetActive(true);
    }

    private void StartGame()
    {
        SceneManager.LoadScene("Game", LoadSceneMode.Single);
    }


    private void QuitFromGame()
    {
        Application.Quit();
    }

    #endregion
}