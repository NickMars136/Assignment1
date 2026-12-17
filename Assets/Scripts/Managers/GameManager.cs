

using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverPanel;

    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f; // pauses the game
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // unpause before reloading
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}