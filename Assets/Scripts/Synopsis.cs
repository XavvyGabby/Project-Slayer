using UnityEngine;
using UnityEngine.InputSystem;  // For new Input System
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class Synopsis : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI synopsisText;
    public GameObject continueButton;

    [Header("Settings")]
    public float typewriterSpeed = 0.03f;  // Speed of text appearing
    public bool useTypewriterEffect = true;

    private string fullText;

    void Start()
    {
        // Hide continue button until text finishes
        if (continueButton != null)
            continueButton.SetActive(false);

        if (useTypewriterEffect && synopsisText != null)
        {
            fullText = synopsisText.text;
            synopsisText.text = "";
            StartCoroutine(TypewriterEffect());
        }
        else
        {
            // Show button immediately if no typewriter
            if (continueButton != null)
                continueButton.SetActive(true);
        }
    }

    IEnumerator TypewriterEffect()
    {
        // Reveal text one character at a time
        foreach (char letter in fullText)
        {
            synopsisText.text += letter;
            yield return new WaitForSeconds(typewriterSpeed);
        }

        // Show continue button after text finishes
        yield return new WaitForSeconds(0.5f);

        if (continueButton != null)
            continueButton.SetActive(true);
    }

    public void OnContinueClicked()
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.ButtonPress();
        }
        SceneManager.LoadScene("MainMenu");
    }

    // Allow skipping typewriter by clicking anywhere
    void Update()
    {
        if (synopsisText != null &&
            synopsisText.text != fullText)
        {
            // New Input System way to check any key
            if (Keyboard.current != null &&
                Keyboard.current.anyKey.wasPressedThisFrame)
            {
                StopAllCoroutines();
                synopsisText.text = fullText;

                if (continueButton != null)
                    continueButton.SetActive(true);
            }

            // Also allow mouse click to skip
            if (Mouse.current != null &&
                Mouse.current.leftButton.wasPressedThisFrame)
            {
                StopAllCoroutines();
                synopsisText.text = fullText;

                if (continueButton != null)
                    continueButton.SetActive(true);
            }
        }
    }
}