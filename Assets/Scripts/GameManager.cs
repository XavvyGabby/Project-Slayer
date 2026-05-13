using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Timer")]
    private float gameTimer = 0f;
    private bool timerRunning = false;
    public string FormattedTime => FormatTime(gameTimer);

    [Header("Checkpoint")]
    private int currentCheckpoint = 0;
    private Vector3 playerSpawnPosition;

    [Header("References")]
    public PlayerHP playerHP;
    public EnemySpawner enemySpawner;

    [Header("UI Screens")]
    public DeathScreen deathScreen;
    public WinScreen winScreen;

    void Awake()
    {
            if (Instance == null)
        {
            Instance = this;
            Debug.Log("GameManager Instance created!");
        }
        else
        {
            Debug.Log("Duplicate GameManager destroyed!");
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        // Find references if not assigned
        if (playerHP == null)
            playerHP = FindAnyObjectByType<PlayerHP>();
        if (enemySpawner == null)
            enemySpawner = FindAnyObjectByType<EnemySpawner>();

        // Save initial spawn position
        if (playerHP != null)
            playerSpawnPosition = playerHP.transform.position;

        // Start timer
        StartTimer();
    }

    void Update()
    {
        if (timerRunning)
            gameTimer += Time.deltaTime;
    }

    // =====================
    // TIMER
    // =====================
    public void StartTimer()
    {
        timerRunning = true;
    }

    public void StopTimer()
    {
        timerRunning = false;
    }

    public void PauseTimer()
    {
        timerRunning = false;
    }

    public void ResumeTimer()
    {
        timerRunning = true;
    }

    string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    // =====================
    // CHECKPOINT
    // =====================
    public void SaveCheckpoint(int wave)
    {
        currentCheckpoint = wave;
        Debug.Log("Checkpoint saved at Wave " + wave);
    }

    public int GetCheckpoint()
    {
        return currentCheckpoint;
    }

    // =====================
    // DEATH
    // =====================
    public void PlayerDied()
    {
        StopTimer();

        // Show death screen with slow motion
        StartCoroutine(SlowMotionDeath());
    }

    IEnumerator SlowMotionDeath()
    {
        Debug.Log("SlowMotionDeath started!");

        float targetTimeScale = 0.2f;

        while (Time.timeScale > targetTimeScale)
        {
            Time.timeScale -= Time.unscaledDeltaTime * 2f;
            yield return null;
        }

        Time.timeScale = targetTimeScale;

        yield return new WaitForSecondsRealtime(1f);

        Time.timeScale = 1f;

        if (deathScreen != null)
        {
            Debug.Log("Showing death screen!");
            deathScreen.ShowDeathScreen(
                currentCheckpoint, gameTimer);
        }
        else
            Debug.LogError("DeathScreen not assigned " +
                "in GameManager Inspector!");
    }

    // =====================
    // RESPAWN
    // =====================
    public void RespawnPlayer()
    {
        if (playerHP == null) return;

        // Restore full health
        playerHP.currentHealth = playerHP.maxHealth;
        playerHP.UpdateHealthUI();

        // Move player to spawn position
        playerHP.transform.position = playerSpawnPosition;

        // Reactivate player
        playerHP.gameObject.SetActive(true);

        // Restart from checkpoint wave
        if (enemySpawner != null)
            enemySpawner.RestartFromWave(currentCheckpoint);

        // Restart timer
        StartTimer();

        Debug.Log("Player respawned at checkpoint " +
            currentCheckpoint);
    }

    // =====================
    // WIN
    // =====================
    public void PlayerWon()
    {
        StopTimer();

        if (winScreen != null)
        {
            Debug.Log("Showing win screen!");
            winScreen.ShowWinScreen(gameTimer);
        }
        else
            Debug.LogError("WinScreen not assigned " +
                "in GameManager Inspector!");
    }
}