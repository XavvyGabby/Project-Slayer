using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void OnPlayClicked()
    {
        // Load game scene
        SceneManager.LoadScene("ProjectSlayer");
        Debug.Log("Starting game!");
    }

    public void OnQuitClicked()
    {
        Debug.Log("Quitting game!");
        Application.Quit();
    }
}
