using System.Collections;
using UnityEngine;
/* BoatScareTrigger is responsible for triggering a scare event when the player enters a specific area on the boat.
 * When the player enters the trigger area, a hand object will appear, potentially moving out from a hidden position,
 * and then disappear after a short duration.
 */
[RequireComponent(typeof(Collider))]
public class BoatScareTrigger : MonoBehaviour
{
    [Header("Trigger Settings")]
    [SerializeField] private string playerTag = "MainCamera";
    [SerializeField] private bool onlyTriggerOnce = true;

    [Header("Hand Object")]
    [SerializeField] private GameObject handObject;

    [Header("Timing")]
    [SerializeField] private float appearDelay = 0f;
    [SerializeField] private float visibleDuration = 1.5f;

    [Header("Optional Movement")]
    [SerializeField] private bool moveHandOut = true;
    [SerializeField] private Transform hiddenPoint;
    [SerializeField] private Transform visiblePoint;
    [SerializeField] private float moveOutSpeed = 4f;
    [SerializeField] private float moveBackSpeed = 6f;

    [Header("Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip scareSound;
    [Range(0f, 1f)]
    [SerializeField] private float scareVolume = 1f;

    private bool hasTriggered = false;

    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    // Ensure the hand starts hidden and at the correct position/rotation
    private void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (handObject != null)
        {
            handObject.SetActive(false);
        }

        if (handObject != null && hiddenPoint != null)
        {
            handObject.transform.position = hiddenPoint.position;
            handObject.transform.rotation = hiddenPoint.rotation;
        }
    }

    // Trigger the scare event when the player enters the trigger area
    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered && onlyTriggerOnce) return;
        if (!other.CompareTag(playerTag)) return;
        if (handObject == null) return;

        hasTriggered = true;
        StartCoroutine(HandScareRoutine());
    }

    // Coroutine that handles the entire scare sequence, including delays, movement, and sound
    private IEnumerator HandScareRoutine()
    {
        if (appearDelay > 0f)
        {
            yield return new WaitForSeconds(appearDelay);
        }

        handObject.SetActive(true);

        if (audioSource != null && scareSound != null)
        {
            audioSource.PlayOneShot(scareSound, scareVolume);
        }

        if (moveHandOut && hiddenPoint != null && visiblePoint != null)
        {
            while (Vector3.Distance(handObject.transform.position, visiblePoint.position) > 0.01f)
            {
                handObject.transform.position = Vector3.MoveTowards(
                    handObject.transform.position,
                    visiblePoint.position,
                    moveOutSpeed * Time.deltaTime
                );

                handObject.transform.rotation = Quaternion.Slerp(
                    handObject.transform.rotation,
                    visiblePoint.rotation,
                    moveOutSpeed * Time.deltaTime
                );

                yield return null;
            }
        }

        yield return new WaitForSeconds(visibleDuration);

        if (moveHandOut && hiddenPoint != null && visiblePoint != null)
        {
            while (Vector3.Distance(handObject.transform.position, hiddenPoint.position) > 0.01f)
            {
                handObject.transform.position = Vector3.MoveTowards(
                    handObject.transform.position,
                    hiddenPoint.position,
                    moveBackSpeed * Time.deltaTime
                );

                handObject.transform.rotation = Quaternion.Slerp(
                    handObject.transform.rotation,
                    hiddenPoint.rotation,
                    moveBackSpeed * Time.deltaTime
                );

                yield return null;
            }
        }

        handObject.SetActive(false);
    }
}