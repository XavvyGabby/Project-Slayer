using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    void Start()
    {
        // Play menu music when main menu loads
        if (AudioManager.instance != null)
            AudioManager.instance.PlayMenuMusic();
    }

    public void OnPlayClicked()
    {
        if (AudioManager.instance != null)
            AudioManager.instance.ButtonPress();

        SceneManager.LoadScene("ProjectSlayer");
    }

    public void OnControlsClicked()
    {
        if (AudioManager.instance != null)
            AudioManager.instance.ButtonPress();

        SceneManager.LoadScene("ControlsAndSettings");
    }

    public void OnQuitClicked()
    {
        if (AudioManager.instance != null)
            AudioManager.instance.ButtonPress();

        Application.Quit();
    }
}