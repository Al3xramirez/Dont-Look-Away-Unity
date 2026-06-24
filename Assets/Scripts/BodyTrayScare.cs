using System.Collections;
using UnityEngine;
/* BodyTrayScare is a script that can be attached to a trigger zone in the game.
 * When the player enters the trigger, it will cause a specified tray object to lift up and then drop down
 */
public class BodyTrayScare : MonoBehaviour
{
    [Header("Trigger Settings")]
    [SerializeField] private string playerTag = "MainCamera";
    [SerializeField] private bool onlyTriggerOnce = true;

    [Header("Tray Object")]
    [SerializeField] private Transform trayToMove;
    [SerializeField] private float liftHeight = 1.2f;
    [SerializeField] private float liftSpeed = 1.5f;
    [SerializeField] private float holdTime = 0.5f;
    [SerializeField] private float dropSpeed = 8f;

    [Header("Sounds")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip liftSound;
    [SerializeField] private AudioClip dropSound;
    [Range(0f, 1f)]
    [SerializeField] private float liftVolume = 0.7f;
    [Range(0f, 1f)]
    [SerializeField] private float dropVolume = 1f;

    private bool hasTriggered = false;
    private Vector3 startPosition;
    private Vector3 liftedPosition;

    // Initialize the start and lifted positions of the tray, and ensure the audio source is set up
    private void Start()
    {
        if (trayToMove != null)
        {
            startPosition = trayToMove.position;
            liftedPosition = startPosition + Vector3.up * liftHeight;
        }

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    // Detect when the player enters the trigger zone, and start the scare routine if conditions are met
    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered && onlyTriggerOnce) return;
        if (!other.CompareTag(playerTag)) return;

        hasTriggered = true;
        StartCoroutine(TrayScareRoutine());
    }

    // Coroutine that handles the lifting and dropping of the tray, as well as playing the appropriate sounds
    private IEnumerator TrayScareRoutine()
    {
        if (trayToMove == null) yield break;

        if (audioSource != null && liftSound != null)
        {
            audioSource.PlayOneShot(liftSound, liftVolume);
        }

        while (Vector3.Distance(trayToMove.position, liftedPosition) > 0.01f)
        {
            trayToMove.position = Vector3.MoveTowards(
                trayToMove.position,
                liftedPosition,
                liftSpeed * Time.deltaTime
            );

            yield return null;
        }

        yield return new WaitForSeconds(holdTime);

        if (audioSource != null && dropSound != null)
        {
            audioSource.PlayOneShot(dropSound, dropVolume);
        }

        while (Vector3.Distance(trayToMove.position, startPosition) > 0.01f)
        {
            trayToMove.position = Vector3.MoveTowards(
                trayToMove.position,
                startPosition,
                dropSpeed * Time.deltaTime
            );

            yield return null;
        }

        trayToMove.position = startPosition;
    }
}
