using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI timerText;

    [Header("Normal Match Timer (counts DOWN)")]
    [SerializeField] private float startTime = 90f;   // ✅ set your default here
    public float timeRemaining;

    private bool timerRunning = false;
    private bool hasEnded = false;

    // Endless
    private bool endlessMode = false;
    private float endlessTime = 0f;

    private WinScreenManager winScreenManager;

    private void Start()
    {
        winScreenManager = FindFirstObjectByType<WinScreenManager>(FindObjectsInactive.Include);

        BeginNormalMode();
    }

    private void Update()
    {
        if (!timerRunning || hasEnded) return;

        if (endlessMode)
        {
            endlessTime += Time.deltaTime;
            UpdateEndlessUI();
            return;
        }

        // Normal countdown
        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            UpdateNormalUI();

            timerRunning = false;
            hasEnded = true;

            TimerEnded();
            return;
        }

        UpdateNormalUI();
    }

    private void UpdateNormalUI()
    {
        float safeTime = Mathf.Max(0f, timeRemaining);

        int minutes = Mathf.FloorToInt(safeTime / 60);
        int seconds = Mathf.FloorToInt(safeTime % 60);

        if (timerText != null)
            timerText.text = "SURVIVE: " + string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    private void UpdateEndlessUI()
    {
        float safeTime = Mathf.Max(0f, endlessTime);

        int minutes = Mathf.FloorToInt(safeTime / 60);
        int seconds = Mathf.FloorToInt(safeTime % 60);

        if (timerText != null)
            timerText.text = "ENDLESS: " + string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    private void TimerEnded()
    {
        Debug.Log("YOU SURVIVED! Timer Reached 0.");

        if (winScreenManager != null)
            winScreenManager.ShowWinScreen();
        else
            Debug.LogError("WinScreenManager not found in scene!");
    }

    public void StopTimer()
    {
        timerRunning = false;
    }

    public void BeginEndlessMode()
    {
        endlessMode = true;
        endlessTime = 0f;

        hasEnded = false;
        timerRunning = true;

        Debug.Log("Endless mode started on: " + gameObject.name);
        UpdateEndlessUI();
    }

    public void BeginNormalMode()
    {
        endlessMode = false;
        endlessTime = 0f;

        timeRemaining = startTime;   // ✅ reset countdown properly
        hasEnded = false;
        timerRunning = true;

        UpdateNormalUI();
    }

    public float GetEndlessTime()
    {
        return endlessTime;
    }

    public bool IsEndlessMode()
    {
        return endlessMode;
    }
}