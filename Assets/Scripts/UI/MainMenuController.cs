using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{

    // Nút Play
    public void PlayGame()
    {
        SceneManager.LoadScene("LevelSelect");
    }


    // Nút Quit
    public void QuitGame()
    {
        Debug.Log("Quit Game!");
        Application.Quit();
    }
}
