using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class DeathScreenManager : MonoBehaviour
{
    [Header("Death Screen UI")]
    public GameObject deathScreen;

    private Camera mainCamera;
    private MonoBehaviour[] cameraScripts;

    [Header("Timer Reference")]
    [SerializeField] private GameTimer gameTimer; // drag your HUDCanvas/GameTimer object here

    [Header("Death Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip deathClip;
    [SerializeField] private float deathDelayRealtime = 0.1f;

    [Header("Force HUD Update")]
    [SerializeField] private Canvas hudCanvas; // drag your HUDCanvas here (recommended)

    [Header("Endless Highscore UI")]
    [SerializeField] private TextMeshProUGUI endlessResultText; // DeathScreen/Panel/YourText TMP

    [Header("Endless Options")]
    [SerializeField] private bool showBestEvenIfZero = true;

    private const string EndlessBestKey = "EndlessBestTime";
    private bool hasShown;

    private void Start()
    {
        if (deathScreen != null) deathScreen.SetActive(false);
        else Debug.LogError("DeathScreen is not assigned in the DeathScreenManager!");

        mainCamera = Camera.main;
        if (mainCamera != null)
            cameraScripts = mainCamera.GetComponents<MonoBehaviour>();

        // Fallback: auto-find if unassigned
        if (gameTimer == null)
            gameTimer = FindFirstObjectByType<GameTimer>(FindObjectsInactive.Include);

        if (hudCanvas == null)
            hudCanvas = FindFirstObjectByType<Canvas>(FindObjectsInactive.Include);

        if (endlessResultText != null)
            endlessResultText.gameObject.SetActive(false);
    }

    public void ShowDeathScreen()
    {
        if (hasShown) return;
        hasShown = true;

        if (deathScreen != null)
            StartCoroutine(ShowDeathScreenRoutine());
        else
            Debug.LogError("DeathScreen GameObject is missing!");
    }

    private IEnumerator ShowDeathScreenRoutine()
    {
        yield return null;

        ForceUIUpdate();

        if (audioSource != null && deathClip != null)
            audioSource.PlayOneShot(deathClip);

        if (deathDelayRealtime > 0f)
            yield return new WaitForSecondsRealtime(deathDelayRealtime);

        deathScreen.SetActive(true);

        UpdateEndlessHighscoreUI();

        if (gameTimer != null)
            gameTimer.StopTimer();

        Time.timeScale = 0f;

        ResetCameraPosition();
    }

    private void UpdateEndlessHighscoreUI()
    {
        if (endlessResultText == null) return;

        // Not endless? Hide the text.
        if (gameTimer == null || !gameTimer.IsEndlessMode())
        {
            endlessResultText.text = "";
            endlessResultText.gameObject.SetActive(false);
            return;
        }

        endlessResultText.gameObject.SetActive(true);
        endlessResultText.color = Color.white;

        float runTime = Mathf.Max(0f, gameTimer.GetEndlessTime());
        float bestTime = PlayerPrefs.GetFloat(EndlessBestKey, 0f);

        bool newBest = runTime > bestTime;

        if (newBest)
        {
            PlayerPrefs.SetFloat(EndlessBestKey, runTime);
            PlayerPrefs.Save();
            bestTime = runTime;
        }

        // Optional: if you don't want to show Best until they've set one
        if (!showBestEvenIfZero && bestTime <= 0f)
        {
            endlessResultText.text = $"Time: {FormatTime(runTime)}";
            return;
        }

        endlessResultText.text = newBest
            ? $"NEW HIGHSCORE\nTime: {FormatTime(runTime)}"
            : $"Time: {FormatTime(runTime)}\nBest: {FormatTime(bestTime)}";
    }

    private string FormatTime(float t)
    {
        int total = Mathf.FloorToInt(t);
        int m = total / 60;
        int s = total % 60;
        return $"{m:00}:{s:00}";
    }

    private void ForceUIUpdate()
    {
        if (hudCanvas != null)
            Canvas.ForceUpdateCanvases();

        if (deathScreen != null)
        {
            RectTransform rt = deathScreen.GetComponent<RectTransform>();
            if (rt != null)
                LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
        }
    }

    private void ResetCameraPosition()
    {
        if (mainCamera == null)
        {
            Debug.LogError("Main Camera not found!");
            return;
        }

        mainCamera.transform.position = new Vector3(0, 0, -10);

        if (cameraScripts != null)
        {
            foreach (MonoBehaviour script in cameraScripts)
            {
                if (script != null) script.enabled = false;
            }
        }
    }

    public void RetryGame()
    {
        Time.timeScale = 1f;

        if (cameraScripts != null)
        {
            foreach (MonoBehaviour script in cameraScripts)
            {
                if (script != null) script.enabled = true;
            }
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}