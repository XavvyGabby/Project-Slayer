using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ControlsSettings : MonoBehaviour
{
    [Header("Settings Sliders")]
    public Slider musicSlider;
    public Slider sfxSlider;

    void Start()
    {
        // Load saved settings if they exist
        if (musicSlider != null)
            musicSlider.value = PlayerPrefs.GetFloat(
                "MusicVolume", 0.8f);

        if (sfxSlider != null)
            sfxSlider.value = PlayerPrefs.GetFloat(
                "SFXVolume", 0.6f);
    }

    public void OnMusicVolumeChanged(float value)
    {
        // Save music volume
        PlayerPrefs.SetFloat("MusicVolume", value);
        PlayerPrefs.Save();

        // Use AudioManager.instance instead of FindAnyObjectByType
        if (AudioManager.instance != null)
            AudioManager.instance.SetMusicVolume(value);


        Debug.Log("Music volume: " + value);
    }

    public void OnSFXVolumeChanged(float value)
    {
        // Save SFX volume
        PlayerPrefs.SetFloat("SFXVolume", value);
        PlayerPrefs.Save();

        // Use AudioManager.instance instead of FindAnyObjectByType
        if (AudioManager.instance != null)
            AudioManager.instance.SetSFXVolume(value);

        Debug.Log("SFX volume: " + value);
    }

    public void OnBackClicked()
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.ButtonPress();
        }
        SceneManager.LoadScene("MainMenu");
    }
}