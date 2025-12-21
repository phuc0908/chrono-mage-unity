using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Level sẽ được mở khóa sau khi qua màn này (Ví dụ: Đang ở Map 1 thì điền 2)")]
    public int levelToUnlock = 2;

    [Tooltip("Tên scene Level Select để quay về")]
    public string levelSelectSceneName = "LevelSelect";

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kiểm tra nếu là Player
        if (other.CompareTag("Player"))
        {
            CompleteLevel();
        }
    }

    private void CompleteLevel()
    {
        // Lưu tiến độ: Chỉ lưu nếu levelToUnlock lớn hơn mốc curent
        // Tránh việc chơi lại Map 1 làm reset progress của Map 3
        int currentReached = PlayerPrefs.GetInt("LevelReached", 1);
        
        if (levelToUnlock > currentReached)
        {
            PlayerPrefs.SetInt("LevelReached", levelToUnlock);
            PlayerPrefs.Save();
        }

        Debug.Log("Level Complete! Unlocked Level: " + levelToUnlock);
        
        // Quay về màn chọn level
        SceneManager.LoadScene(levelSelectSceneName);
    }
}
