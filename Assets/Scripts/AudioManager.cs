using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("---Audio Sources---")]
    public AudioSource MusicSource;
    public AudioSource SFXSource;

    [Header("---Audio Clips---")]
    public AudioClip bowDrawClip;
    public AudioClip arrowShootClip;
    public AudioClip spearAttackClip;
    public AudioClip swordAttackClip;
    public AudioClip backgroundMusicClip;
    public AudioClip playerWalkClip;
    public AudioClip playerDamageClip;
    public AudioClip buttonPressClip;
    public AudioClip menuMusicClip;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            // Listen for scene changes
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Automatically called every time a scene loads
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("Scene loaded: " + scene.name);

        switch (scene.name)
        {
            case "Synopsis":
                PlayMenuMusic();
                break;

            case "MainMenu":
                PlayMenuMusic();
                break;

            case "ControlsAndSettings":
                PlayMenuMusic();
                break;

            case "ProjectSlayer":
                PlayGameMusic();
                break;

            default:
                Debug.LogWarning("AudioManager: " +
                    "No music assigned for scene: " +
                    scene.name);
                break;
        }
    }

    void OnDestroy()
    {
        // Clean up listener when destroyed
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        // Play music for starting scene
        string currentScene =
            SceneManager.GetActiveScene().name;

        if (currentScene == "Synopsis" ||
            currentScene == "MainMenu" ||
            currentScene == "ControlsAndSettings")
            PlayMenuMusic();
        else
            PlayGameMusic();
    }

    // Play menu music
    public void PlayMenuMusic()
    {
        if (MusicSource == null || menuMusicClip == null)
        {
            Debug.LogWarning("AudioManager: " +
                "Music Source or Menu Music not assigned!");
            return;
        }

        // Don't restart if already playing menu music
        if (MusicSource.clip == menuMusicClip &&
            MusicSource.isPlaying)
            return;

        MusicSource.clip = menuMusicClip;
        MusicSource.loop = true;
        MusicSource.Play();
        Debug.Log("Playing menu music!");
    }

    // Play game music
    public void PlayGameMusic()
    {
        if (MusicSource == null ||
            backgroundMusicClip == null)
        {
            Debug.LogWarning("AudioManager: " +
                "Music Source or Game Music not assigned!");
            return;
        }

        // Don't restart if already playing game music
        if (MusicSource.clip == backgroundMusicClip &&
            MusicSource.isPlaying)
            return;

        MusicSource.clip = backgroundMusicClip;
        MusicSource.loop = true;
        MusicSource.Play();
        Debug.Log("Playing game music!");
    }

    // Rest of existing methods stay the same...
    public void PlayBowDraw()
    {
        if (SFXSource != null && bowDrawClip != null)
            SFXSource.PlayOneShot(bowDrawClip);
        else
            Debug.LogWarning("AudioManager: " +
                "SFX Source or Bow Draw Clip not assigned!");
    }

    public void PlayArrowShoot()
    {
        if (SFXSource != null && arrowShootClip != null)
            SFXSource.PlayOneShot(arrowShootClip);
        else
            Debug.LogWarning("AudioManager: " +
                "SFX Source or Arrow Shoot Clip not assigned!");
    }

    public void PlaySpearAttack()
    {
        if (SFXSource != null && spearAttackClip != null)
            SFXSource.PlayOneShot(spearAttackClip);
        else
            Debug.LogWarning("AudioManager: " +
                "SFX Source or Spear Attack Clip not assigned!");
    }

    public void PlaySwordAttack()
    {
        if (SFXSource != null && swordAttackClip != null)
            SFXSource.PlayOneShot(swordAttackClip);
        else
            Debug.LogWarning("AudioManager: " +
                "SFX Source or Sword Attack Clip not assigned!");
    }

    public void PlayerWalk()
    {
        if (SFXSource != null && playerWalkClip != null)
            SFXSource.PlayOneShot(playerWalkClip);
        else
            Debug.LogWarning("AudioManager: " +
                "SFX Source or Player Walk Clip not assigned!");
    }

    public void PlayerDamage()
    {
        if (SFXSource != null && playerDamageClip != null)
            SFXSource.PlayOneShot(playerDamageClip);
        else
            Debug.LogWarning("AudioManager: " +
                "SFX Source or Player Damage Clip not assigned!");
    }

    public void ButtonPress()
    {
        if (SFXSource != null && buttonPressClip != null)
            SFXSource.PlayOneShot(buttonPressClip);
        else
            Debug.LogWarning("AudioManager: " +
                "SFX Source or Button Press Clip not assigned!");
    }

    public void SetMusicVolume(float volume)
    {
        if (MusicSource != null)
            MusicSource.volume = volume;
        else
            Debug.LogWarning("AudioManager: " +
                "Music Source not assigned!");
    }

    public void SetSFXVolume(float volume)
    {
        if (SFXSource != null)
            SFXSource.volume = volume;
        else
            Debug.LogWarning("AudioManager: " +
                "SFX Source not assigned!");
    }

    public static AudioManager GetInstance()
    {
        if (instance != null)
            return instance;

        GameObject AudioObj =
            GameObject.FindWithTag("Audio");
        if (AudioObj != null)
        {
            instance = AudioObj.GetComponent<AudioManager>();
            return instance;
        }

        Debug.LogError("AudioManager: Could not find " +
            "AudioManager!");
        return null;
    }
}