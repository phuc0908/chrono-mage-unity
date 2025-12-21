using UnityEngine;
using TMPro; // Dùng TextMeshPro

public class LevelTimer : MonoBehaviour
{
    [SerializeField] private float timeRemaining = 60f; // Thời gian đếm ngược (giây)
    [SerializeField] private TextMeshProUGUI timerText;

    private bool timerIsRunning = false;

    private void Start()
    {
        timerIsRunning = true;
    }

    private void Update()
    {
        if (timerIsRunning)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                UpdateTimerDisplay(timeRemaining);
            }
            else
            {
                timeRemaining = 0;
                timerIsRunning = false;
                
                // Hết giờ -> Game Over
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.GameOver();
                }
            }
        }
    }

    public void AddTime(float seconds)
    {
        timeRemaining += seconds;
        UpdateTimerDisplay(timeRemaining);
    }

    private void UpdateTimerDisplay(float timeToDisplay)
    {
        timeToDisplay += 1; // Hiển thị đẹp hơn (ví dụ 9.1s -> hiện 10s)
        float minutes = Mathf.FloorToInt(timeToDisplay / 60);
        float seconds = Mathf.FloorToInt(timeToDisplay % 60);

        if (timerText != null)
        {
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }
}
