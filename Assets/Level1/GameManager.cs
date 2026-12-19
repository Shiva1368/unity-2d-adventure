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
    public float timeLimit = 60f;

    private float remainingTime;
    private int collectedApples;
    private bool gameFinished;
    private bool isGoalReached;
    private bool isGamePaused;

    void Start()
    {
        Time.timeScale = 1f;
        AdventureTouchInput.Reset();
        AdventureTouchUI.Create();
        if (GetComponent<AdventureStageDirector>() == null)
            gameObject.AddComponent<AdventureStageDirector>();

        remainingTime = timeLimit;
        collectedApples = 0;
        isGamePaused = false;
        gameFinished = false;
        isGoalReached = false;

        if (appleCounterText != null) appleCounterText.text = "Apples: " + collectedApples + "/" + totalApplesToWin;
        if (timerText != null) timerText.text = "Time: " + Mathf.RoundToInt(remainingTime) + "s";
        SetPauseButtonLabel("Pause");

        var music = FindObjectOfType<AudioSource>();
        if (music != null && music.clip != null)
        {
            music.spatialBlend = 0f;
            music.loop = true;
            music.volume = Mathf.Clamp01(music.volume <= 0f ? 0.45f : music.volume);
            if (!music.isPlaying) music.Play();
        }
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
        if (timerText != null) timerText.text = "Time: " + Mathf.CeilToInt(remainingTime) + "s";
        if (isGoalReached && collectedApples >= totalApplesToWin) EndGame();
    }

    public void CollectApple()
    {
        if (gameFinished || isGamePaused) return;
        collectedApples++;
        if (appleCounterText != null) appleCounterText.text = "Apples: " + collectedApples + "/" + totalApplesToWin;
        if (collectedApples >= totalApplesToWin && isGoalReached) EndGame();
    }

    private void EndGame()
    {
        if (gameFinished) return;
        gameFinished = true;
        Time.timeScale = 1f;
        isGamePaused = false;
        if (isGoalReached && remainingTime > 0f && collectedApples >= totalApplesToWin) WinGame();
        else LoseGame();
    }

    public void WinGame()
    {
        int stage = Mathf.Clamp(PlayerPrefs.GetInt("AdventureStage", 1), 1, 5);
        PlayerPrefs.SetInt("AdventureUnlocked", Mathf.Max(PlayerPrefs.GetInt("AdventureUnlocked", 1), Mathf.Min(5, stage + 1)));
        PlayerPrefs.Save();
        if (winPanel != null) winPanel.SetActive(true);
        HideGameplayHud();
    }

    public void LoseGame()
    {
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

    public void SetGoalReached(bool reached) { isGoalReached = reached; }

    public void TogglePause()
    {
        if (gameFinished) return;
        isGamePaused = !isGamePaused;
        Time.timeScale = isGamePaused ? 0f : 1f;
        SetPauseButtonLabel(isGamePaused ? "Resume" : "Pause");
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        AdventureTouchInput.Reset();
        SceneManager.LoadScene("StartScene");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        AdventureTouchInput.Reset();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        int stage = Mathf.Clamp(PlayerPrefs.GetInt("AdventureStage", 1), 1, 5);
        if (stage < 5)
        {
            PlayerPrefs.SetInt("AdventureStage", stage + 1);
            PlayerPrefs.Save();
            SceneManager.LoadScene("Level1");
        }
        else
        {
            PlayerPrefs.SetInt("AdventureStage", 1);
            PlayerPrefs.Save();
            SceneManager.LoadScene("StartScene");
        }
    }
}
