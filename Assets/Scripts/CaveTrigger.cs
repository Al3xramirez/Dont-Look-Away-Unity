using UnityEngine;

/* CaveTrigger is a component that can be attached to trigger volumes in the game world, such as the entrance to a cave.
 * When the player enters the trigger, it changes the fog settings to create a more claustrophobic atmosphere and plays cave ambience sounds.
 * 
 */

[RequireComponent(typeof(Collider))]
public class CaveTrigger : MonoBehaviour
{
    [Header("Trigger Settings")]
    [SerializeField] private string playerTag = "MainCamera";

    [Header("Cave Fog Settings")]
    [SerializeField] private Color caveFogColor = new Color(0.01f, 0.01f, 0.01f);
    [SerializeField] private FogMode caveFogMode = FogMode.ExponentialSquared;
    [Range(0f, 0.3f)]
    [SerializeField] private float caveFogDensity = 0.15f;

    [Header("Cave Audio")]
    [SerializeField] private AudioSource caveAudioSource;
    [SerializeField] private AudioClip caveAmbience;
    [Range(0f, 1f)]
    [SerializeField] private float caveVolume = 1f;

    private bool originalFogEnabled;
    private Color originalFogColor;
    private FogMode originalFogMode;
    private float originalFogDensity;

    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    // sets fog settings to create a more claustrophobic atmosphere
    // and plays cave ambience sounds when the player enters the trigger
    private void Start()
    {
        originalFogEnabled = RenderSettings.fog;
        originalFogColor = RenderSettings.fogColor;
        originalFogMode = RenderSettings.fogMode;
        originalFogDensity = RenderSettings.fogDensity;

        if (caveAudioSource != null)
        {
            caveAudioSource.loop = true;
            caveAudioSource.playOnAwake = false;
            caveAudioSource.volume = caveVolume;

            if (caveAmbience != null)
            {
                caveAudioSource.clip = caveAmbience;
            }
        }
    }

    // applies cave fog settings and plays cave ambience sounds when the player enters the trigger
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        ApplyCaveFog();
        PlayCaveAmbience();
    }

    // restores original fog settings and stops cave ambience sounds when the player exits the trigger
    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        RestoreOriginalFog();
        StopCaveAmbience();
    }

    // applies the cave fog settings to create a more claustrophobic atmosphere
    private void ApplyCaveFog()
    {
        RenderSettings.fog = true;
        RenderSettings.fogColor = caveFogColor;
        RenderSettings.fogMode = caveFogMode;
        RenderSettings.fogDensity = caveFogDensity;
    }

    // restores the original fog settings when the player exits the cave trigger
    private void RestoreOriginalFog()
    {
        RenderSettings.fog = originalFogEnabled;
        RenderSettings.fogColor = originalFogColor;
        RenderSettings.fogMode = originalFogMode;
        RenderSettings.fogDensity = originalFogDensity;
    }

    // plays the cave ambience sound if an audio source and clip are assigned,
    // and ensures it loops while the player is in the cave trigger
    private void PlayCaveAmbience()
    {
        if (caveAudioSource == null) return;

        if (caveAmbience != null)
        {
            caveAudioSource.clip = caveAmbience;
        }

        caveAudioSource.volume = caveVolume;

        if (!caveAudioSource.isPlaying)
        {
            caveAudioSource.Play();
        }
    }

    // stops the cave ambience sound when the player exits the cave trigger
    private void StopCaveAmbience()
    {
        if (caveAudioSource != null && caveAudioSource.isPlaying)
        {
            caveAudioSource.Stop();
        }
    }
}