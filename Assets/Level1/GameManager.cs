using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // سایر متغیرها و متدهای شما...

    public TextMeshProUGUI appleCounterText;
    public TextMeshProUGUI timerText;
    public GameObject winPanel;
    public GameObject losePanel;
    public GameObject gameUI;
    public GameObject stopButton;
    public int totalApples = 16;
    public int totalApplesToWin = 16;

    public float timeLimit = 15f;
    private float remainingTime;

    private int collectedApples = 0;
    private bool gameFinished = false;
    private bool isGoalReached = false;
    private bool isGamePaused = false;

    void Start()
    {
        remainingTime = timeLimit;
        collectedApples = 0;
        isGamePaused = false;
    }

    void Update()
    {
        if (gameFinished) return;
        if (isGamePaused) return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0)
        {
            remainingTime = 0;
            EndGame();
        }

        timerText.text = "Time: " + Mathf.RoundToInt(remainingTime).ToString() + "s";

        if (isGoalReached && collectedApples >= totalApplesToWin)
        {
            EndGame();
        }
    }

    public void CollectApple()
    {
        if (gameFinished || isGamePaused) return;

        collectedApples++;
        appleCounterText.text = "Apples: " + collectedApples;

        if (collectedApples >= totalApplesToWin && isGoalReached)
        {
            EndGame();
        }
    }

    private void EndGame()
    {
        gameFinished = true;

        if (isGoalReached && remainingTime > 0 && collectedApples >= totalApplesToWin)
        {
            WinGame();
        }
        else
        {
            LoseGame();
        }
    }

    public void WinGame()
    {
        Debug.Log("Player Wins!");
        winPanel.SetActive(true);
        gameUI.SetActive(false);
        stopButton.SetActive(false); // مخفی کردن دکمه توقف
    }

    public void LoseGame()
    {
        Debug.Log("Player Loses!");
        losePanel.SetActive(true);
        gameUI.SetActive(false);
        stopButton.SetActive(false); // مخفی کردن دکمه توقف
    }

    private void ReturnToMenu()
    {
        SceneManager.LoadScene("StartScene");
    }

    public void SetGoalReached(bool reached)
    {
        isGoalReached = reached;
    }

    public void TogglePause()
    {
        if (isGamePaused)
        {
            Time.timeScale = 1f;
            isGamePaused = false;
            stopButton.GetComponentInChildren<TMP_Text>().text = "Pause";
        }
        else
        {
            Time.timeScale = 0f;
            isGamePaused = true;
            stopButton.GetComponentInChildren<TMP_Text>().text = "Play";
        }
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("StartScene");
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // متد جدید برای بارگذاری مرحله بعدی
    public void LoadNextLevel()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.Log("No more levels!");
        }
    }
}
