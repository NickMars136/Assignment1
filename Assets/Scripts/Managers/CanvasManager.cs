using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CanvasManager : MonoBehaviour
{

    private enum MenuType
    {
        MainMenu,
        SettingsMenu,
        PauseMenu
    }


    [Header("Ui Elements")]
    [SerializeField] Button startButton;
    [SerializeField] Button settingsButton;
    [SerializeField] Button quitButton;
    [SerializeField] Button backButton;
    [SerializeField] Button resumeButton;
    [SerializeField] Button mainMenuButton;

    [Header("in Game UI")]

    [SerializeField] private TMP_Text livesText;


    [Header("Menus References")]
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject settingsMenu;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (startButton)
            startButton.onClick.AddListener(() => SceneManager.LoadScene("Game"));
        if (settingsButton)
            settingsButton.onClick.AddListener(() => SetMenu(MenuType.SettingsMenu));
        if (mainMenuButton)
            mainMenuButton.onClick.AddListener(() => SceneManager.LoadScene("MainMenu"));
        if (quitButton)
            quitButton.onClick.AddListener(QuitButtonClicked);
        if (backButton)
            backButton.onClick.AddListener(() => SetMenu(MenuType.MainMenu));
        if (resumeButton)
            resumeButton.onClick.AddListener(() => SetMenu(MenuType.PauseMenu));
    }
    private void OnDestroy()
    {
        if (startButton)
            startButton.onClick.RemoveAllListeners();
        if (settingsButton)
            settingsButton.onClick.RemoveAllListeners();
        if (mainMenuButton)
            mainMenuButton.onClick.RemoveAllListeners();
        if (quitButton)
            quitButton.onClick.RemoveAllListeners();
        if (backButton)
            backButton.onClick.RemoveAllListeners();
        if (resumeButton)
            resumeButton.onClick.RemoveAllListeners();
    }
    void QuitButtonClicked()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    void SetMenu(MenuType type)
    {
        if (mainMenu) mainMenu.SetActive(type == MenuType.MainMenu);
        if (settingsMenu) settingsMenu.SetActive(type == MenuType.SettingsMenu);
        if (pauseMenu) pauseMenu.SetActive(type == MenuType.PauseMenu);
    }   
    

    
}