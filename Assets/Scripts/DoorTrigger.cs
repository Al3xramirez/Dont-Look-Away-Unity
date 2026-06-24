using System.Collections;
using UnityEngine;
/*DoorTrigger is a script that can be attached to a trigger zone in the game. 
 * When the player enters the trigger zone, 
 * it will cause a specified door to swing open in a scary manner
 */
[RequireComponent(typeof(Collider))]
public class DoorTrigger : MonoBehaviour
{
    [Header("Trigger Settings")]
    [SerializeField] private string playerTag = "MainCamera";
    [SerializeField] private bool onlyTriggerOnce = true;

    [Header("Door Settings")]
    [SerializeField] private Transform doorPivot;
    [SerializeField] private float closedYRotation = 0f;
    [SerializeField] private float openYRotation = 90f;

    [Header("Panic Swing")]
    [SerializeField] private float panicDuration = 2f;
    [SerializeField] private float panicSwingSpeed = 20f;

    [Header("Final Open")]
    [SerializeField] private float finalOpenSpeed = 2f;

    [Header("Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip panicSound;
    [SerializeField] private AudioClip finalOpenSound;
    [Range(0f, 1f)]
    [SerializeField] private float soundVolume = 1f;

    private bool hasTriggered = false;

    // Ensure the collider is set to trigger mode when the script is added to a GameObject
    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    // Initialize the audio source reference at the start of the game
    private void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    // Detect when the player enters the trigger zone, and start the door scare routine if conditions are met
    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered && onlyTriggerOnce) return;
        if (!other.CompareTag(playerTag)) return;
        if (doorPivot == null) return;

        hasTriggered = true;
        StartCoroutine(DoorScareRoutine());
    }

    // Coroutine that handles the door swinging open in a scary manner, including sound effects and timing
    private IEnumerator DoorScareRoutine()
    {
        Quaternion closedRotation = Quaternion.Euler(
            doorPivot.eulerAngles.x,
            closedYRotation,
            doorPivot.eulerAngles.z
        );

        Quaternion openRotation = Quaternion.Euler(
            doorPivot.eulerAngles.x,
            openYRotation,
            doorPivot.eulerAngles.z
        );

        if (audioSource != null && panicSound != null)
        {
            audioSource.PlayOneShot(panicSound, soundVolume);
        }

        float timer = 0f;

        while (timer < panicDuration)
        {
            timer += Time.deltaTime;

            float swingValue = Mathf.PingPong(Time.time * panicSwingSpeed, 1f);
            doorPivot.rotation = Quaternion.Slerp(closedRotation, openRotation, swingValue);

            yield return null;
        }

        if (audioSource != null && finalOpenSound != null)
        {
            audioSource.PlayOneShot(finalOpenSound, soundVolume);
        }

        while (Quaternion.Angle(doorPivot.rotation, openRotation) > 1f)
        {
            doorPivot.rotation = Quaternion.Slerp(
                doorPivot.rotation,
                openRotation,
                finalOpenSpeed * Time.deltaTime
            );

            yield return null;
        }

        doorPivot.rotation = openRotation;
    }
}