using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;

    private void Start()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    public void ShowGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    // Retry
    public void OnRetryButton()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.RetryLevel();
    }

    // Menu
    public void OnMenuButton()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.ReturnToMenu();
    }
}
