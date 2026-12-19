using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    public void StartGame()
    {
        Time.timeScale = 1f;
        PlayerPrefs.SetInt("AdventureStage", 1);
        PlayerPrefs.Save();
        SceneManager.LoadScene("Level1");
    }

    public void QuitGame()
    {
        Debug.Log("END GAME");
        Application.Quit();
    }
}
