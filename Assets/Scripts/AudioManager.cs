using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource forestAmbienceSource;
    [SerializeField] private AudioSource loopSource;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip playerJumpscare;
    [SerializeField] private AudioClip pagePickupSound;
    [SerializeField] private AudioClip playerNormalBreathing;
    [SerializeField] private AudioClip playerHeavyBreathing;
    [SerializeField] private AudioClip loseGameSound;
    [SerializeField] private AudioClip forestSoundTrack;
    [SerializeField] private AudioClip walkingFootsteps;
    [SerializeField] private AudioClip stab1;
    [SerializeField] private AudioClip stab2;
    [SerializeField] private AudioClip bonecrack;
    [SerializeField] private AudioClip flatline;

    [Header("Sound Volumes")]
    [Range(0f, 1f)]
    [SerializeField] private float playerJumpscareVolume = 1f;

    [Range(0f, 1f)]
    [SerializeField] private float pagePickupVolume = 1f;

    [Range(0f, 1f)]
    [SerializeField] private float playerNormalBreathingVolume = 1f;

    [Range(0f, 1f)]
    [SerializeField] private float playerHeavyBreathingVolume = 1f;

    [Range(0f, 1f)]
    [SerializeField] private float loseGameVolume = 1f;

    [Range(0f, 1f)]
    [SerializeField] private float forestAmbienceVolume = 1f;

    [Range(0f, 1f)]
    [SerializeField] private float walkingFootstepsVolume = 1f;
    [Range(0f, 1f)]
    [SerializeField] private float stabVolume = 1f;
    [Range(0f, 1f)]
    [SerializeField] private float boneCrackVolume = 1f;
    [Range(0f, 1f)]
    [SerializeField] private float flatlineVolume = 1f;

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
        if (sfxSource == null)
        {
            Debug.LogWarning("SFX Source is not assigned on AudioManager.");
        }

        if (forestAmbienceSource == null)
        {
            Debug.LogWarning("Forest Ambience Source is not assigned on AudioManager.");
        }

        PlayForestAmbience();
    }

    public void PlayPlayerJumpscareSound()
    {
        PlaySound(playerJumpscare, playerJumpscareVolume);
    }

    public void PlayPagePickupSound()
    {
        PlaySound(pagePickupSound, pagePickupVolume);
    }

    public void PlayPlayerNormalBreathing()
    {
        PlaySound(playerNormalBreathing, playerNormalBreathingVolume);
    }

    public void PlayPlayerHeavyBreathing()
    {
        PlaySound(playerHeavyBreathing, playerHeavyBreathingVolume);
    }

    public void PlayGameOverSound()
    {
        PlaySound(loseGameSound, loseGameVolume);
    }

    public void PlayWalkingFootsteps()
    {
        PlaySound(walkingFootsteps, walkingFootstepsVolume);
    }
    
    public void PlayStab1()
    {
        PlaySound(stab1, stabVolume);
    }
    
    public void PlayStab2()
    {
        PlaySound(stab2, stabVolume);
    }
    
    public void PlayBoneCrack()
    {
        PlaySound(bonecrack, boneCrackVolume);
    }
    
    public void PlayFlatline()
    {
        if (flatline != null && loopSource != null)
        {
            loopSource.clip = flatline;
            loopSource.volume = flatlineVolume;
            loopSource.loop = true;
            loopSource.Play();
        }
        PlaySound(flatline, flatlineVolume);
    }

    private void PlaySound(AudioClip clip, float volume)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip, volume);
        }
    }
    

    public void PlayForestAmbience()
    {
        if (forestAmbienceSource == null || forestSoundTrack == null) return;

        forestAmbienceSource.clip = forestSoundTrack;
        forestAmbienceSource.loop = true;
        forestAmbienceSource.volume = forestAmbienceVolume;

        if (!forestAmbienceSource.isPlaying)
        {
            forestAmbienceSource.Play();
        }
    }

    public void StopForestAmbience()
    {
        if (forestAmbienceSource != null && forestAmbienceSource.isPlaying)
        {
            forestAmbienceSource.Stop();
        }
    }
}