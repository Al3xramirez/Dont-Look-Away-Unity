using System.Collections;
using UnityEngine;
/* LightFlicker is a script that can be attached to a trigger zone in the game. 
 * When the player enters the trigger zone, 
 * it will cause specified lights to flicker on and off in a random pattern for a short duration, 
 * creating a scary effect.
 */
[RequireComponent(typeof(Collider))]
public class LightFlicker: MonoBehaviour
{
    [Header("Trigger Settings")]
    [SerializeField] private string playerTag = "MainCamera";
    [SerializeField] private bool onlyTriggerOnce = true;

    [Header("Lights")]
    [SerializeField] private Light[] lightsToFlicker;
    [SerializeField] private float flickerDuration = 3f;
    [SerializeField] private float minFlickerDelay = 0.05f;
    [SerializeField] private float maxFlickerDelay = 0.2f;
    [SerializeField] private bool turnOffAtEnd = false;

    [Header("Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip flickerSound;
    [Range(0f, 1f)]
    [SerializeField] private float flickerVolume = 1f;

    private bool hasTriggered = false;
    private float[] originalIntensities;

    // Ensure the collider is set to trigger mode when the script is added to a GameObject
    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    // Initialize the audio source reference and store original light intensities at the start of the game
    private void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        originalIntensities = new float[lightsToFlicker.Length];

        for (int i = 0; i < lightsToFlicker.Length; i++)
        {
            if (lightsToFlicker[i] != null)
            {
                originalIntensities[i] = lightsToFlicker[i].intensity;
            }
        }
    }

    // Detect when the player enters the trigger zone, and start the flicker routine if conditions are met
    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered && onlyTriggerOnce) return;
        if (!other.CompareTag(playerTag)) return;

        hasTriggered = true;
        StartCoroutine(FlickerRoutine());
    }

    // Coroutine that handles the flickering of the lights and plays the flicker sound
    private IEnumerator FlickerRoutine()
    {
        if (audioSource != null && flickerSound != null)
        {
            audioSource.PlayOneShot(flickerSound, flickerVolume);
        }

        float timer = 0f;

        while (timer < flickerDuration)
        {
            bool lightsOn = Random.value > 0.5f;

            for (int i = 0; i < lightsToFlicker.Length; i++)
            {
                if (lightsToFlicker[i] == null) continue;

                lightsToFlicker[i].intensity = lightsOn ? originalIntensities[i] : 0f;
            }

            float delay = Random.Range(minFlickerDelay, maxFlickerDelay);
            timer += delay;

            yield return new WaitForSeconds(delay);
        }

        for (int i = 0; i < lightsToFlicker.Length; i++)
        {
            if (lightsToFlicker[i] == null) continue;

            lightsToFlicker[i].intensity = turnOffAtEnd ? 0f : originalIntensities[i];
        }
    }
}