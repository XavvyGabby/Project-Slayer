using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // Singleton instance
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
        // Set up singleton
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        // IMPORTANT: Tag this GameObject as "audio" in the Inspector for easy connection by other scripts
        // To use elsewhere: AudioManager audioManager = GameObject.FindWithTag("audio").GetComponent<AudioManager>();
    }

    void Start()
    {
        // Play background music on game start
        if (MusicSource != null && backgroundMusicClip != null)
        {
            MusicSource.clip = backgroundMusicClip;
            MusicSource.loop = true;
            MusicSource.Play();
        }
        else
        {
            Debug.LogWarning("AudioManager: Music Source or Background Music Clip not assigned!");
        }
    }

    void Update()
    {
        
    }

    // Play bow draw sound
    public void PlayBowDraw()
    {
        if (SFXSource != null && bowDrawClip != null)
        {
            SFXSource.PlayOneShot(bowDrawClip);
        }
        else
        {
            Debug.LogWarning("AudioManager: SFX Source or Bow Draw Clip not assigned!");
        }
    }

    // Play arrow shoot sound
    public void PlayArrowShoot()
    {
        if (SFXSource != null && arrowShootClip != null)
        {
            SFXSource.PlayOneShot(arrowShootClip);
        }
        else
        {
            Debug.LogWarning("AudioManager: SFX Source or Arrow Shoot Clip not assigned!");
        }
    }

    // Play spear attack sound
    public void PlaySpearAttack()
    {
        if (SFXSource != null && spearAttackClip != null)
        {
            SFXSource.PlayOneShot(spearAttackClip);
        }
        else
        {
            Debug.LogWarning("AudioManager: SFX Source or Spear Attack Clip not assigned!");
        }
    }

    // Play sword attack sound
    public void PlaySwordAttack()
    {
        if (SFXSource != null && swordAttackClip != null)
        {
            SFXSource.PlayOneShot(swordAttackClip);
        }
        else
        {
            Debug.LogWarning("AudioManager: SFX Source or Sword Attack Clip not assigned!");
        }
    }

    // Play player walk sound
    public void PlayerWalk()
    {
        if (SFXSource != null && playerWalkClip != null)
        {
            SFXSource.PlayOneShot(playerWalkClip);
        }
        else
        {
            Debug.LogWarning("AudioManager: SFX Source or Player Walk Clip not assigned!");
        }
    }   

    // Play player damage sound
    public void PlayerDamage()
    {
        if (SFXSource != null && playerDamageClip != null)
        {
            SFXSource.PlayOneShot(playerDamageClip);
        }
        else
        {
            Debug.LogWarning("AudioManager: SFX Source or Player Damage Clip not assigned!");
        }
    }

    // Play button press sound
    public void ButtonPress()
    {
        // You can assign a button press sound clip and play it here
        if (SFXSource != null && buttonPressClip != null)
        {
            SFXSource.PlayOneShot(buttonPressClip);
        }

        else 
        {
            Debug.LogWarning("AudioManager: SFX Source or Button Press Clip not assigned!");
        }
    }

    // Play menu music
    public void PlayMenuMusic()
    {
        if (MusicSource != null && menuMusicClip != null)
        {
            MusicSource.clip = menuMusicClip;
            MusicSource.loop = true;
            MusicSource.Play();
        }
        else
        {
            Debug.LogWarning("AudioManager: Music Source or Menu Music Clip not assigned!");
        }
    }

    // Static helper method to find AudioManager by tag
    public static AudioManager GetInstance()
    {
        if (instance != null)
            return instance;

        GameObject AudioObj = GameObject.FindWithTag("Audio");
        if (AudioObj != null)
        {
            instance = AudioObj.GetComponent<AudioManager>();
            return instance;
        }

        Debug.LogError("AudioManager: Could not find AudioManager! Make sure a GameObject tagged as 'audio' exists in the scene.");
        return null;
    }

    // Set music volume
    public void SetMusicVolume(float volume)
    {
        if (MusicSource != null)
        {
            MusicSource.volume = volume;
            Debug.Log("Music volume set to: " + volume);
        }
        else
            Debug.LogWarning("AudioManager: Music Source not assigned!");
    }

    // Set SFX volume
    public void SetSFXVolume(float volume)
    {
        if (SFXSource != null)
        {
            SFXSource.volume = volume;
            Debug.Log("SFX volume set to: " + volume);
        }
        else
            Debug.LogWarning("AudioManager: SFX Source not assigned!");
    }
}
