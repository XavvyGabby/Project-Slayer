using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossHPBar : MonoBehaviour
{
    [Header("UI References")]
    public Slider hpSlider;
    public TextMeshProUGUI bossNameText;
    public TextMeshProUGUI hpText;
    public GameObject bossHPPanel;

    [Header("Settings")]
    public string bossName = "Ancient Dragon";
    public float smoothSpeed = 5f;    // How fast bar fills/drains

    private float targetHP;
    private float maxHP;

    void Start()
    {
        // Hide panel until boss spawns
        if (bossHPPanel != null)
            bossHPPanel.SetActive(false);

        if (bossNameText != null)
            bossNameText.text = bossName;
    }

    void Update()
    {
        // Smoothly update the slider value
        if (hpSlider != null)
        {
            hpSlider.value = Mathf.Lerp(
                hpSlider.value,
                targetHP,
                smoothSpeed * Time.deltaTime
            );
        }
    }

    // Called when boss spawns
    public void InitializeBossHP(int max)
    {
        maxHP = max;
        targetHP = max;

        if (hpSlider != null)
        {
            hpSlider.maxValue = max;
            hpSlider.value = max;
        }

        UpdateHPText(max, max);

        // Show panel
        if (bossHPPanel != null)
            bossHPPanel.SetActive(true);
    }

    // Called when boss takes damage
    public void UpdateHP(int current, int max)
    {
        targetHP = current;
        UpdateHPText(current, max);
    }

    void UpdateHPText(int current, int max)
    {
        if (hpText != null)
            hpText.text = current + " / " + max;
    }

    // Called when boss dies
    public void HideBossHP()
    {
        if (bossHPPanel != null)
            bossHPPanel.SetActive(false);
    }
}
