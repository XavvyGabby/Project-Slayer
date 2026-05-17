using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class WinScreen : MonoBehaviour
{
    [Header("UI References")]
    public GameObject winScreenPanel;
    public TextMeshProUGUI winTimeText;
    public TextMeshProUGUI congratsText;

    void Start()
    {
        if (winScreenPanel != null)
            winScreenPanel.SetActive(false);
    }

    public void ShowWinScreen(float time)
    {
        if (winScreenPanel != null)
            winScreenPanel.SetActive(true);

        if (congratsText != null)
            congratsText.text = "YOU WIN!";

        if (winTimeText != null)
        {
            int minutes = Mathf.FloorToInt(time / 60f);
            int seconds = Mathf.FloorToInt(time % 60f);
            winTimeText.text = string.Format(
                "Completed in: {0:00}:{1:00}",
                minutes, seconds);
        }
    }

    public void OnMainMenuClicked()
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.ButtonPress();
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu"); // ← must match scene name
    }

    public void OnPlayAgainClicked()
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.ButtonPress();
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene("ProjectSlayer"); // ← must match scene name
    }
}