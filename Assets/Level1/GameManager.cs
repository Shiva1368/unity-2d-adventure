using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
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
        // Always restore normal time when entering or restarting a level.
        Time.timeScale = 1f;

        remainingTime = timeLimit;
        collectedApples = 0;
        isGamePaused = false;
        gameFinished = false;
        isGoalReached = false;

        if (appleCounterText != null)
            appleCounterText.text = "Apples: " + collectedApples;

        if (timerText != null)
            timerText.text = "Time: " + Mathf.RoundToInt(remainingTime) + "s";

        SetPauseButtonLabel("Pause");
    }

    void Update()
    {
        if (gameFinished || isGamePaused) return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            EndGame();
        }

        if (timerText != null)
            timerText.text = "Time: " + Mathf.RoundToInt(remainingTime) + "s";

        if (isGoalReached && collectedApples >= totalApplesToWin)
            EndGame();
    }

    public void CollectApple()
    {
        if (gameFinished || isGamePaused) return;

        collectedApples++;

        if (appleCounterText != null)
            appleCounterText.text = "Apples: " + collectedApples;

        if (collectedApples >= totalApplesToWin && isGoalReached)
            EndGame();
    }

    private void EndGame()
    {
        if (gameFinished) return;

        gameFinished = true;
        Time.timeScale = 1f;
        isGamePaused = false;

        if (isGoalReached && remainingTime > 0f && collectedApples >= totalApplesToWin)
            WinGame();
        else
            LoseGame();
    }

    public void WinGame()
    {
        Debug.Log("Player Wins!");

        if (winPanel != null) winPanel.SetActive(true);
        HideGameplayHud();
    }

    public void LoseGame()
    {
        Debug.Log("Player Loses!");

        if (losePanel != null) losePanel.SetActive(true);
        HideGameplayHud();
    }

    private void HideGameplayHud()
    {
        if (gameUI != null) gameUI.SetActive(false);
        if (appleCounterText != null) appleCounterText.gameObject.SetActive(false);
        if (timerText != null) timerText.gameObject.SetActive(false);
        if (stopButton != null) stopButton.SetActive(false);
    }

    private void SetPauseButtonLabel(string label)
    {
        if (stopButton == null) return;

        TMP_Text buttonText = stopButton.GetComponentInChildren<TMP_Text>();
        if (buttonText != null) buttonText.text = label;
    }

    public void SetGoalReached(bool reached)
    {
        isGoalReached = reached;
    }

    public void TogglePause()
    {
        if (gameFinished) return;

        isGamePaused = !isGamePaused;
        Time.timeScale = isGamePaused ? 0f : 1f;
        SetPauseButtonLabel(isGamePaused ? "Play" : "Pause");
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("StartScene");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;

        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextSceneIndex);
        else
            Debug.Log("No more levels!");
    }
}
