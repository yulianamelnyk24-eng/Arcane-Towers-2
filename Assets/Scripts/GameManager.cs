
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("End Game UI")]
    public GameObject endGamePanel;
    public TMP_Text resultText;

    [Header("Match Timer")]
    public TMP_Text timerText;
    public float matchDuration = 240f;

    [Header("Timer Colors")]
    public Color normalTimerColor =
        new Color(1f, 0.92f, 0.72f);

    public Color warningTimerColor =
        new Color(1f, 0.2f, 0.12f);

    [Header("Timer Warning")]
    public float warningStartTime = 60f;
    public float warningPulseSpeed = 3f;

    private float timeRemaining;
    private bool timerFinished = false;

    public bool IsGameOver { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Time.timeScale = 1f;
        timeRemaining = matchDuration;
    }

    private void Start()
    {
        if (endGamePanel != null)
            endGamePanel.SetActive(false);

        UpdateTimerDisplay();
    }

    private void Update()
    {
        if (IsGameOver || timerFinished)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            timerFinished = true;

            Debug.Log("Час матчу завершився!");
        }

        UpdateTimerDisplay();
        UpdateTimerColor();
    }

    private void UpdateTimerDisplay()
    {
        if (timerText == null)
            return;

        int minutes =
            Mathf.FloorToInt(timeRemaining / 60f);

        int seconds =
            Mathf.FloorToInt(timeRemaining % 60f);

        // Відображаємо тільки цифри.
        timerText.text =
            minutes.ToString("00") + ":" +
            seconds.ToString("00");
    }

    private void UpdateTimerColor()
    {
        if (timerText == null)
            return;

        // Звичайний колір до останньої хвилини.
        if (timeRemaining > warningStartTime)
        {
            timerText.color = normalTimerColor;
            return;
        }

        // Пульсація червоного кольору
        // протягом останньої хвилини.
        float pulse = Mathf.PingPong(
            Time.unscaledTime * warningPulseSpeed,
            1f
        );

        timerText.color = Color.Lerp(
            normalTimerColor,
            warningTimerColor,
            pulse
        );
    }

    public void EndGame(Team winner)
    {
        if (IsGameOver)
            return;

        IsGameOver = true;
        CancelInvoke();

        if (winner == Team.Player)
        {
            resultText.text = "ПЕРЕМОГА!!!";
            Debug.Log("ПЕРЕМОГА!");
        }
        else
        {
            resultText.text = "ПОРАЗКА!";
            Debug.Log("ПОРАЗКА!");
        }

        if (endGamePanel != null)
            endGamePanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
