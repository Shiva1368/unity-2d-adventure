using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    // Start the game
    public void StartGame()
    {
        SceneManager.LoadScene("Level1"); // Name of the game scene
    }

    // Quit the game
    public void QuitGame()
    {
        Debug.Log("END GAME"); // Shown in the Unity editor console
        Application.Quit(); // Quits the game (only works in a built version)
    }
}
