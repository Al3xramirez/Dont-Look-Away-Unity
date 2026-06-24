using UnityEngine;
/*
 * This is a simple script that can be attached to a trigger zone in the game. When the player enters the trigger, it will play a specified sound effect.
 * This can and should be used for any trigger sounds in the game!!!!
 */
[RequireComponent(typeof(Collider))]
public class SoundTrigger : MonoBehaviour
{
    [Header("Trigger Settings")]
    [SerializeField] private string playerTag = "MainCamera";
    [SerializeField] private bool onlyTriggerOnce = true;

    [Header("Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip soundToPlay;
    [Range(0f, 1f)]
    [SerializeField] private float volume = 1f;

    private bool hasTriggered = false;

    // Ensure the collider is set to trigger mode when the script is added to a GameObject
    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    // Ensure the audio source is set up at the start of the game
    private void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    // Detect when the player enters the trigger zone, and play the sound if conditions are met
    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered && onlyTriggerOnce) return;
        if (!other.CompareTag(playerTag)) return;

        hasTriggered = true;

        if (audioSource != null && soundToPlay != null)
        {
            audioSource.PlayOneShot(soundToPlay, volume);
        }
    }
}