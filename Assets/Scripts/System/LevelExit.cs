using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [Header("Boss Lock")]
    [SerializeField] private EnemyHealth bossHealth;
    public int levelToUnlock = 2; // Thêm lại dòng này
    public string levelSelectSceneName = "LevelSelect"; // Thêm lại dòng này
    private Animator anim;
    private bool isOpened = false;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        // Nếu Boss đã chết và Checkpoint chưa mở -> Mở Checkpoint
        if (!isOpened && bossHealth != null && bossHealth.IsDead)
        {
            OpenCheckpoint();
        }
    }

    private void OpenCheckpoint()
    {
        isOpened = true;
        if (anim != null)
        {
            anim.SetTrigger("open"); // Tên trigger animation mở của bạn
        }
        Debug.Log("Boss defeated! Checkpoint is now open.");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Chỉ cho qua màn nếu đã mở (Boss đã chết)
            if (isOpened)
            {
                CompleteLevel();
            }
            else
            {
                Debug.Log("You must defeat the boss first!");
            }
        }
    }

    private void CompleteLevel()
    {
        // Lưu tiến độ: Chỉ lưu nếu levelToUnlock lớn hơn mốc curent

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
