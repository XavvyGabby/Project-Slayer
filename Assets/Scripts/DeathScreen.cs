using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class DeathScreen : MonoBehaviour
{
    [Header("UI References")]
    public GameObject deathScreenPanel;
    public TextMeshProUGUI youDiedText;
    public TextMeshProUGUI waveReachedText;
    public TextMeshProUGUI deathTimeText;

    void Start()
    {
        // Hide death screen at start
        if (deathScreenPanel != null)
            deathScreenPanel.SetActive(false);
    }

    public void ShowDeathScreen(int wave, float time)
    {
        Debug.Log("ShowDeathScreen called! Wave: " + wave);

        if (deathScreenPanel == null)
        {
            Debug.LogError("deathScreenPanel is NULL!");
            return;
        }

        Debug.Log("Setting panel active...");
        deathScreenPanel.SetActive(true);
        Debug.Log("Panel should be visible now!");

        if (waveReachedText != null)
            waveReachedText.text = wave == 0 ?
                "Wave Reached: Wave 1" :
                "Wave Reached: Wave " + wave;

        if (deathTimeText != null)
        {
            int minutes = Mathf.FloorToInt(time / 60f);
            int seconds = Mathf.FloorToInt(time % 60f);
            deathTimeText.text = string.Format(
                "Time: {0:00}:{1:00}", minutes, seconds);
        }
    }

    public void OnRetryClicked()
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.ButtonPress();
        }
        // Hide death screen
        if (deathScreenPanel != null)
            deathScreenPanel.SetActive(false);

        // Respawn from checkpoint
        if (GameManager.Instance != null)
            GameManager.Instance.RespawnPlayer();
    }

    // In DeathScreen.cs
    public void OnMainMenuClicked()
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.ButtonPress();
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu"); // ← must match scene name
    }
}