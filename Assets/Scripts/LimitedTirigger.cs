using UnityEngine;
/* This script can be attached to a trigger zone in the game. When the player enters the trigger, 
 * it will play a random sound from a specified list
 * 
 *
 */
[RequireComponent(typeof(Collider))]
public class LimitedTrigger : MonoBehaviour
{
    [Header("Trigger Settings")]
    [SerializeField] private string playerTag = "MainCamera";
    [SerializeField] private int maxTotalTriggers = 3;
    [SerializeField] private bool onlyTriggerOncePerTileCopy = true;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] randomSounds;
    [Range(0f, 1f)]
    [SerializeField] private float volume = 1f;

    private static int totalTimesTriggered = 0;
    private bool thisCopyTriggered = false;
    private static int lastSoundIndex = -1;
    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        if (onlyTriggerOncePerTileCopy && thisCopyTriggered) return;

        if (totalTimesTriggered >= maxTotalTriggers) return;

        thisCopyTriggered = true;
        totalTimesTriggered++;

        PlayRandomSound();

        Debug.Log($"Limited tile trigger used {totalTimesTriggered}/{maxTotalTriggers}");
    }

    private void PlayRandomSound()
    {
        if (audioSource == null) return;
        if (randomSounds == null || randomSounds.Length == 0) return;

        int randomIndex = Random.Range(0, randomSounds.Length);

        // Prevent the same sound from playing twice in a row, if there is more than one sound
        if (randomSounds.Length > 1)
        {
            int safetyCounter = 0;

            while (randomIndex == lastSoundIndex && safetyCounter < 10)
            {
                randomIndex = Random.Range(0, randomSounds.Length);
                safetyCounter++;
            }
        }

        AudioClip chosenClip = randomSounds[randomIndex];

        if (chosenClip == null) return;

        lastSoundIndex = randomIndex;

        audioSource.clip = chosenClip;
        audioSource.volume = volume;
        audioSource.Play();

        Debug.Log($"Playing random sound: {chosenClip.name}");
    }
}