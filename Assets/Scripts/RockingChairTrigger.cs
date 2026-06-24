using System.Collections;
using UnityEngine;
/* Responsible for rocking a chair when the player enters a specific area.
 * When the player enters the trigger, it can play a sound and rock the chair back and forth for a set duration.
 */
public class RockingChair : MonoBehaviour
{
    [Header("Trigger Settings")]
    [SerializeField] private string playerTag = "MainCamera";
    [SerializeField] private bool onlyTriggerOnce = true;

    [Header("Rocking Chair")]
    [SerializeField] private Transform rockingChair;
    [SerializeField] private float rockAngle = 8f;
    [SerializeField] private float rockSpeed = 8f;
    [SerializeField] private float rockDuration = 3f;
    [SerializeField] private Vector3 rockingAxis = Vector3.right;

    [Header("Optional Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip rockingSound;
    [Range(0f, 1f)]
    [SerializeField] private float rockingSoundVolume = 1f;

    private bool hasTriggered = false;
    private Coroutine rockingCoroutine;
    private Quaternion startRotation;

    private void Start()
    {
        if (rockingChair != null)
        {
            startRotation = rockingChair.localRotation;
        }

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered && onlyTriggerOnce) return;

        if (!other.CompareTag(playerTag)) return;

        hasTriggered = true;

        if (rockingCoroutine != null)
        {
            StopCoroutine(rockingCoroutine);
        }

        rockingCoroutine = StartCoroutine(RockChairRoutine());
    }

    private IEnumerator RockChairRoutine()
    {
        if (rockingChair == null) yield break;

        if (audioSource != null && rockingSound != null)
        {
            audioSource.PlayOneShot(rockingSound, rockingSoundVolume);
        }

        float timer = 0f;

        while (timer < rockDuration)
        {
            timer += Time.deltaTime;

            float fadeOut = 1f - (timer / rockDuration);
            float angle = Mathf.Sin(Time.time * rockSpeed) * rockAngle * fadeOut;

            rockingChair.localRotation = startRotation * Quaternion.AngleAxis(angle, rockingAxis);

            yield return null;
        }

        rockingChair.localRotation = startRotation;
    }
}
