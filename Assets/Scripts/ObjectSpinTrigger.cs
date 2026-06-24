using System.Collections;
using UnityEngine;
/* CemeteryCrossSpinTrigger is a component that can be attached to a trigger collider in the game world.
 * When the player enters the trigger, it causes specified cross objects to lift up, spin rapidly in the air, 
 * and then drop back down, creating a spooky effect wow cool.
 */
[RequireComponent(typeof(Collider))]
public class CemeteryCrossSpinTrigger : MonoBehaviour
{
    [Header("Trigger Settings")]
    [SerializeField] private string playerTag = "MainCamera";
    [SerializeField] private bool onlyTriggerOnce = true;

    [Header("Cross Objects")]
    [SerializeField] private Transform[] crossesToMove;

    [Header("Movement Settings")]
    [SerializeField] private float liftHeight = 1f;
    [SerializeField] private float liftSpeed = 2f;
    [SerializeField] private float spinDuration = 2f;
    [SerializeField] private float spinSpeed = 720f;
    [SerializeField] private float dropSpeed = 4f;

    [Header("Optional Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip scareSound;
    [Range(0f, 1f)]
    [SerializeField] private float scareVolume = 1f;

    private bool hasTriggered = false;
    private Vector3[] originalPositions;
    private Quaternion[] originalRotations;

    // ensure the collider is set as a trigger for interaction
    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    // Start is called before the first frame update,
    // it initializes the original positions and rotations of the crosses to move,
    // and sets up the audio source if needed.
    private void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        originalPositions = new Vector3[crossesToMove.Length];
        originalRotations = new Quaternion[crossesToMove.Length];

        for (int i = 0; i < crossesToMove.Length; i++)
        {
            if (crossesToMove[i] != null)
            {
                originalPositions[i] = crossesToMove[i].position;
                originalRotations[i] = crossesToMove[i].rotation;
            }
        }
    }

    // OnTriggerEnter is called when another collider enters the trigger,
    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered && onlyTriggerOnce) return;
        if (!other.CompareTag(playerTag)) return;

        hasTriggered = true;
        StartCoroutine(CrossScareRoutine());
    }

    // CrossScareRoutine is a coroutine that handles the entire sequence of lifting, spinning, and dropping the crosses,
    // as well as playing the scare sound if specified.
    private IEnumerator CrossScareRoutine()
    {
        
        StartCoroutine(PlaySoundRepeatedly(3));

        // Lift crosses up
        bool stillLifting = true;

        while (stillLifting)
        {
            stillLifting = false;

            for (int i = 0; i < crossesToMove.Length; i++)
            {
                if (crossesToMove[i] == null) continue;

                Vector3 targetPosition = originalPositions[i] + Vector3.up * liftHeight;

                crossesToMove[i].position = Vector3.MoveTowards(
                    crossesToMove[i].position,
                    targetPosition,
                    liftSpeed * Time.deltaTime
                );

                if (Vector3.Distance(crossesToMove[i].position, targetPosition) > 0.01f)
                {
                    stillLifting = true;
                }
            }

            yield return null;
        }

        // Spin rapidly in the air
        float timer = 0f;

        while (timer < spinDuration)
        {
            timer += Time.deltaTime;

            for (int i = 0; i < crossesToMove.Length; i++)
            {
                if (crossesToMove[i] == null) continue;

                crossesToMove[i].Rotate(Vector3.up * spinSpeed * Time.deltaTime, Space.World);
            }

            yield return null;
        }

        // Drop crosses back down
        bool stillDropping = true;

        while (stillDropping)
        {
            stillDropping = false;

            for (int i = 0; i < crossesToMove.Length; i++)
            {
                if (crossesToMove[i] == null) continue;

                crossesToMove[i].position = Vector3.MoveTowards(
                    crossesToMove[i].position,
                    originalPositions[i],
                    dropSpeed * Time.deltaTime
                );

                if (Vector3.Distance(crossesToMove[i].position, originalPositions[i]) > 0.01f)
                {
                    stillDropping = true;
                }
            }

            yield return null;
        }

        // Reset final position and rotation cleanly
        for (int i = 0; i < crossesToMove.Length; i++)
        {
            if (crossesToMove[i] == null) continue;

            crossesToMove[i].position = originalPositions[i];
            crossesToMove[i].rotation = originalRotations[i];
        }
    }

    private IEnumerator PlaySoundRepeatedly(int repeatCount)
    {
        for (int i = 0; i < repeatCount; i++)
        {
            if (audioSource != null && scareSound != null)
            {
                audioSource.PlayOneShot(scareSound, scareVolume);
            }

            yield return new WaitForSeconds(2.5f);
        }
    }
}