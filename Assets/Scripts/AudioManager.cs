
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Background Music")]
    public AudioSource musicSource;
    public AudioClip backgroundMusic;
    [Range(0f, 1f)]
    public float musicVolume = 0.35f;

    [Header("Sound Effects")]
    public AudioSource sfxSource;

    [Header("Card Sounds")]
    public AudioClip cardSelectSound;
    public AudioClip cardPlaySound;

    [Header("Unit Attack Sounds")]
    public AudioClip warriorAttackSound;
    public AudioClip golemAttackSound;
    public AudioClip archerAttackSound;
    public AudioClip droneAttackSound;

    [Header("Spell Sounds")]
    public AudioClip fireballSound;
    public AudioClip healSound;

    [Header("Volume")]
    [Range(0f, 1f)]
    public float sfxVolume = 0.8f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (musicSource == null)
            musicSource = GetComponent<AudioSource>();

        if (musicSource != null && backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.playOnAwake = false;
            musicSource.volume = musicVolume;
            musicSource.Play();

            Debug.Log("Background music started!");
        }
    }

    // =================================
    // CARD SOUNDS
    // =================================

    public void PlayCardSelect()
    {
        PlaySFX(cardSelectSound);
    }

    public void PlayCardPlay()
    {
        PlaySFX(cardPlaySound);
    }

    // =================================
    // UNIT ATTACK SOUNDS
    // =================================

    public void PlayWarriorAttack()
    {
        PlaySFX(warriorAttackSound);
    }

    public void PlayGolemAttack()
    {
        PlaySFX(golemAttackSound);
    }

    public void PlayArcherAttack()
    {
        PlaySFX(archerAttackSound);
    }

    public void PlayDroneAttack()
    {
        PlaySFX(droneAttackSound);
    }

    // =================================
    // SPELL SOUNDS
    // =================================

    public void PlayFireball()
    {
        PlaySFX(fireballSound);
    }

    public void PlayHeal()
    {
        PlaySFX(healSound);
    }

    // =================================
    // PLAY SOUND
    // =================================

    private void PlaySFX(AudioClip clip)
    {
        if (sfxSource == null || clip == null)
            return;

        sfxSource.PlayOneShot(clip, sfxVolume);
    }

    // =================================
    // VOLUME SETTINGS
    // =================================

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);

        if (musicSource != null)
            musicSource.volume = musicVolume;
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
    }
}
