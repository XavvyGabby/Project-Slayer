using UnityEngine;
using TMPro;

public class TimerUI : MonoBehaviour
{
    public TextMeshProUGUI timerText;

    void Update()
    {
        if (GameManager.Instance != null && timerText != null)
            timerText.text = "Time: " +
                GameManager.Instance.FormattedTime;
    }
}