using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    // متدی برای شروع بازی
    public void StartGame()
    {
        SceneManager.LoadScene("Level1"); // نام صحنه بازی
    }

    // متدی برای خروج از بازی
    public void QuitGame()
    {
        Debug.Log("END GAME"); // این پیام در ویرایشگر Unity نمایش داده می‌شود
        Application.Quit(); // خروج از بازی (کار می‌کند فقط در نسخه نهایی)
    }
}
