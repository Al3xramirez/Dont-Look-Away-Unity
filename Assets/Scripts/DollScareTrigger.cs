using System.Collections;
using UnityEngine;
/* DollScareTrigger is responsible for triggering a scare when the player enters a specific area.
 * When the player enters the trigger, 
 * it can play a sound and move a scare object (like a doll) towards the player to create a jump scare effect.
 */
public class DollScareTrigger : MonoBehaviour
{
    [Header("Trigger Settings")]
    [SerializeField] private string playerTag = "MainCamera";
    [SerializeField] private bool onlyTriggerOnce = true;

    [Header("Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip scareSound;
    [Range(0f, 1f)]
    [SerializeField] private float scareSoundVolume = 1f;

    [Header("Moving Scare Object")]
    [SerializeField] private GameObject scareObject;
    [SerializeField] private Transform endPoint;
    [SerializeField] private float moveSpeed = 8f;

    private bool hasTriggered = false;

    // Ensure we have an AudioSource component if one isn't assigned
    private void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    // Trigger the scare when the player enters the collider
    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered && onlyTriggerOnce) return;

        if (!other.CompareTag(playerTag)) return;

        hasTriggered = true;
        StartCoroutine(PlayScareRoutine());
    }

    // Coroutine to handle playing the scare sound and moving the scare object towards the player
    private IEnumerator PlayScareRoutine()
    {
        if (audioSource != null && scareSound != null)
        {
            audioSource.PlayOneShot(scareSound, scareSoundVolume);
        }

        if (scareObject != null && endPoint != null)
        {
            while (Vector3.Distance(scareObject.transform.position, endPoint.position) > 0.1f)
            {
                scareObject.transform.position = Vector3.MoveTowards(
                    scareObject.transform.position,
                    endPoint.position,
                    moveSpeed * Time.deltaTime
                );

                yield return null;
            }
        }
    }
}
