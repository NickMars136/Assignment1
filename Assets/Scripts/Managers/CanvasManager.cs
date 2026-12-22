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
        PauseMenu,
        None
    }

    [Header("UI Elements")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button mainMenuButton;

    [Header("In Game UI")]
    [SerializeField] private TMP_Text livesText;

    [Header("Menus References")]
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject settingsMenu;
    [SerializeField] private GameObject GameOver;
    void Start()
    {
        Time.timeScale = 1f;

        if (startButton)
            startButton.onClick.AddListener(StartGame);

        if (settingsButton)
            settingsButton.onClick.AddListener(() => SetMenu(MenuType.SettingsMenu));

        if (quitButton)
            quitButton.onClick.AddListener(QuitButtonClicked);

        if(backButton)
            backButton.onClick.AddListener(() =>
             SetMenu(pauseMenu ? MenuType.PauseMenu : MenuType.MainMenu));

        if (resumeButton)
            resumeButton.onClick.AddListener(ResumeGame);

        if (mainMenuButton)
            mainMenuButton.onClick.AddListener(LoadMainMenu);

        if (pauseMenu)
            pauseMenu.SetActive(false);
        if (GameOver)
            GameOver.SetActive(false);
        else
            Debug.LogWarning("Pause Menu is not assigned!");
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            Debug.Log("P KEY PRESSED");

            if (pauseMenu == null)
            {
                Debug.LogError("Pause Menu is NOT assigned!");
                return;
            }

            if (pauseMenu.activeSelf)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    private void PauseGame()
    {
        SetMenu(MenuType.PauseMenu);
        Debug.Log("GAME PAUSED");
    }

    private void ResumeGame()
    {
        SetMenu(MenuType.None);
        Debug.Log("GAME RESUMED");
    }

    private void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Game");
    }
    private void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Title");
    }

    private void SetMenu(MenuType type)
    {
        if (mainMenu)
            mainMenu.SetActive(type == MenuType.MainMenu);

        if (settingsMenu)
            settingsMenu.SetActive(type == MenuType.SettingsMenu);

        if (pauseMenu)
            pauseMenu.SetActive(type == MenuType.PauseMenu);

        bool paused = type == MenuType.PauseMenu
            || (type == MenuType.SettingsMenu && pauseMenu);
        Time.timeScale = paused ? 0f : 1f;
    }

    private void QuitButtonClicked()
    {
        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnDestroy()
    {
        if (startButton)
            startButton.onClick.RemoveListener(StartGame);

        if (quitButton)
            quitButton.onClick.RemoveListener(QuitButtonClicked);

        if (resumeButton)
            resumeButton.onClick.RemoveListener(ResumeGame);

        if (mainMenuButton)
            mainMenuButton.onClick.RemoveListener(LoadMainMenu);
    }
}