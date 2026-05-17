using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void OnPlayClicked()
    {
        SceneManager.LoadScene("ProjectSlayer");
    }

    public void OnControlsClicked()
    {
        SceneManager.LoadScene("ControlsAndSettings");
    }

    public void OnQuitClicked()
    {
        Application.Quit();
    }
}
