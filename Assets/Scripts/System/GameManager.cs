using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI Reference")]
    public GameOverUI gameOverUI; // Kéo script GameOverUI vào đây

    private bool isGameOver = false;

    private void Awake()
    {
        // Singleton Pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        Debug.Log("Game Over!");

        // Dừng thời gian
        Time.timeScale = 0f;

        // Hiện UI
        if (gameOverUI != null)
        {
            gameOverUI.ShowGameOver();
        }
    }

    public void RetryLevel()
    {
        // Reset time scale về 1 trước khi load lại
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelSelect"); // Đổi thành tên scene menu của bạn
    }
}
