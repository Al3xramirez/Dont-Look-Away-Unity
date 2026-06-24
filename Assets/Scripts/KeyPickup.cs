using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider))]
public class KeyPickup : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private string playerTag = "MainCamera";
    [SerializeField] private Key interactionKey = Key.E;

    [Header("Optional Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip pickupSound;
    [Range(0f, 1f)]
    [SerializeField] private float volume = 1f;

    private bool playerNearby = false;
    private bool collected = false;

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

    private void Update()
    {
        if (collected) return;
        if (!playerNearby) return;

        if (Keyboard.current[interactionKey].wasPressedThisFrame)
        {
            PickUpKey();
        }
    }

    private void PickUpKey()
    {
        if (PlayerKey.Instance == null) return;

        collected = true;
        PlayerKey.Instance.PickUpKey();

        if (PageUIManager.Instance != null)
        {
            PageUIManager.Instance.HidePrompt();
        }

        if (audioSource != null && pickupSound != null)
        {
            audioSource.PlayOneShot(pickupSound, volume);
        }

        gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.CompareTag(playerTag))
        {
            playerNearby = true;

            if (PageUIManager.Instance != null)
            {
                PageUIManager.Instance.ShowPrompt($"Press {interactionKey} to pick up key");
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