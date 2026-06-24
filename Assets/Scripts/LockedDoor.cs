using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider))]
public class LockedDoor : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private string playerTag = "MainCamera";
    [SerializeField] private Key interactionKey = Key.E;

    [Header("Door")]
    [SerializeField] private Transform doorTransform;
    [SerializeField] private float openYRotation = 90f;
    [SerializeField] private float openSpeed = 3f;
    [SerializeField] private bool consumeKeyOnUse = true;

    [Header("Sounds")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip lockedSound;
    [SerializeField] private AudioClip openSound;
    [Range(0f, 1f)]
    [SerializeField] private float volume = 1f;

    private bool playerNearby = false;
    private bool doorOpened = false;
    private Quaternion closedRotation;
    private Quaternion openRotation;

    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void Start()
    {
        if (doorTransform == null)
        {
            doorTransform = transform;
        }

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        closedRotation = doorTransform.localRotation;
        openRotation = closedRotation * Quaternion.Euler(0f, openYRotation, 0f);
    }

    private void Update()
    {
        if (doorOpened) return;
        if (!playerNearby) return;

        if (Keyboard.current[interactionKey].wasPressedThisFrame)
        {
            TryOpenDoor();
        }
    }

    private void TryOpenDoor()
    {
        if (PlayerKey.Instance == null) return;

        if (!PlayerKey.Instance.HasKey)
        {
            if (audioSource != null && lockedSound != null)
            {
                audioSource.PlayOneShot(lockedSound, volume);
            }
            PageUIManager.Instance?.ShowPrompt("Door is locked. Find the key!");
            Debug.Log("Door is locked. Need a key.");
            return;
        }

        doorOpened = true;

        if (consumeKeyOnUse)
        {
            PlayerKey.Instance.UseKey();
        }

        if (PageUIManager.Instance != null)
        {
            PageUIManager.Instance.HidePrompt();
        }

        if (audioSource != null && openSound != null)
        {
            audioSource.PlayOneShot(openSound, volume);
        }

        StartCoroutine(OpenDoorRoutine());
    }

    private IEnumerator OpenDoorRoutine()
    {
        while (Quaternion.Angle(doorTransform.localRotation, openRotation) > 0.5f)
        {
            doorTransform.localRotation = Quaternion.Slerp(
                doorTransform.localRotation,
                openRotation,
                openSpeed * Time.deltaTime
            );

            yield return null;
        }

        doorTransform.localRotation = openRotation;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (doorOpened) return;

        if (other.CompareTag(playerTag))
        {
            playerNearby = true;

            if (PageUIManager.Instance != null)
            {
                PageUIManager.Instance.ShowPrompt($"Press {interactionKey} to open");
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            playerNearby = false;

            if (PageUIManager.Instance != null)
            {
                PageUIManager.Instance.HidePrompt();
            }
        }
    }
}