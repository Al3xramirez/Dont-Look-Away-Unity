using System.Collections;
using UnityEngine;
/* * HangingBodySwingTrigger is a script that can be attached to a trigger zone in the game. 
 * When the player enters the trigger, it will cause a hanging body (or similar object) 
 * to quickly drop down into view and then swing side to side for a short duration, creating a scary effect.
 *
 */
[RequireComponent(typeof(Collider))]
public class HangingBodySwingTrigger : MonoBehaviour
{
    [Header("Trigger Settings")]
    [SerializeField] private string playerTag = "MainCamera";
    [SerializeField] private bool onlyTriggerOnce = true;

    [Header("Body Pivot")]
    [SerializeField] private Transform bodyPivot;

    [Header("Drop Settings")]
    [SerializeField] private float hiddenAngle = -90f;
    [SerializeField] private float visibleAngle = 0f;
    [SerializeField] private float dropSpeed = 8f;

    [Header("Swing Settings")]
    [SerializeField] private float startingSwingAmount = 35f;
    [SerializeField] private float swingSpeed = 4f;
    [SerializeField] private float settleDuration = 5f;

    [Header("Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip dropSound;
    [SerializeField] private AudioClip swingSound;
    [Range(0f, 1f)]
    [SerializeField] private float soundVolume = 1f;

    private bool hasTriggered = false;
    private Quaternion hiddenRotation;
    private Quaternion visibleRotation;

    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    // Initialize the audio source and set up the hidden/visible rotations for the body pivot
    private void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (bodyPivot != null)
        {
            hiddenRotation = Quaternion.Euler(hiddenAngle, bodyPivot.localEulerAngles.y, bodyPivot.localEulerAngles.z);
            visibleRotation = Quaternion.Euler(visibleAngle, bodyPivot.localEulerAngles.y, bodyPivot.localEulerAngles.z);

            bodyPivot.localRotation = hiddenRotation;
        }
    }
    // Detect when the player enters the trigger zone, and start the body scare routine if conditions are met
    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered && onlyTriggerOnce) return;
        if (!other.CompareTag(playerTag)) return;
        if (bodyPivot == null) return;

        hasTriggered = true;
        StartCoroutine(BodyScareRoutine());
    }

    // used to begin the pendulum type of swing
    private IEnumerator BodyScareRoutine()
    {
        if (audioSource != null && dropSound != null)
        {
            audioSource.PlayOneShot(dropSound, soundVolume);
        }

        // Body quickly swings/drops down into view
        while (Quaternion.Angle(bodyPivot.localRotation, visibleRotation) > 1f)
        {
            bodyPivot.localRotation = Quaternion.Slerp(
                bodyPivot.localRotation,
                visibleRotation,
                dropSpeed * Time.deltaTime
            );

            yield return null;
        }

        bodyPivot.localRotation = visibleRotation;

        if (audioSource != null && swingSound != null)
        {
            audioSource.PlayOneShot(swingSound, soundVolume);
        }

        // Body swings side to side and slowly settles
        float timer = 0f;

        while (timer < settleDuration)
        {
            timer += Time.deltaTime;

            float progress = timer / settleDuration;
            float currentSwingAmount = Mathf.Lerp(startingSwingAmount, 0f, progress);

            float swingAngle = Mathf.Sin(Time.time * swingSpeed) * currentSwingAmount;

            bodyPivot.localRotation = visibleRotation * Quaternion.Euler(0f, 0f, swingAngle);

            yield return null;
        }

        bodyPivot.localRotation = visibleRotation;
    }
}