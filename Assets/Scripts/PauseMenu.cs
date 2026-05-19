using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [Header("UI References")]
    public GameObject pauseMenuPanel;

    private bool isPaused = false;
    private InputSystem_Actions inputActions;

    void Awake()
    {
        inputActions = new InputSystem_Actions();
    }

    void OnEnable() { inputActions.Player.Enable(); }
    void OnDisable() { inputActions.Player.Disable(); }

    void Start()
    {
        // Make sure pause menu is hidden at start
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);
    }

    void Update()
    {
        // Press Escape to toggle pause
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        isPaused = true;

        // Show pause menu
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(true);

        // Pause time
        Time.timeScale = 0f;

        // Pause timer
        if (GameManager.Instance != null)
            GameManager.Instance.PauseTimer();

        // Disable player input during pause
        inputActions.Player.Disable();

        // Optional: play button sound
        if (AudioManager.instance != null)
            AudioManager.instance.ButtonPress();

        Debug.Log("Game Paused!");
    }

    public void ResumeGame()
    {
        isPaused = false;

        // Hide pause menu
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);

        // Resume time
        Time.timeScale = 1f;

        // Resume timer
        if (GameManager.Instance != null)
            GameManager.Instance.ResumeTimer();

        // Re-enable player input after pause
        inputActions.Player.Enable();

        // Optional: play button sound
        if (AudioManager.instance != null)
            AudioManager.instance.ButtonPress();

        Debug.Log("Game Resumed!");
    }

    public void RetryGame()
    {
        // Reset time scale first
        Time.timeScale = 1f;
        isPaused = false;

        if (AudioManager.instance != null)
            AudioManager.instance.ButtonPress();

        // Restart from checkpoint
        if (GameManager.Instance != null)
            GameManager.Instance.RespawnPlayer();

        // Hide pause menu
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);
    }

    public void GoToMainMenu()
    {
        // Reset time scale before leaving
        Time.timeScale = 1f;
        isPaused = false;

        if (AudioManager.instance != null)
            AudioManager.instance.ButtonPress();

        SceneManager.LoadScene("MainMenu");
    }
}