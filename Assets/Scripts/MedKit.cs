using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider))]
public class MedKit : MonoBehaviour
{
    [Header("Med Kit Settings")]
    [SerializeField] private int healAmount = 1;
    [SerializeField] private Key interactionKey = Key.E;

    [Header("Optional Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip pickupSound;
    [Range(0f, 1f)]
    [SerializeField] private float pickupVolume = 1f;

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
        if (GameManager.Instance == null) return;
        if (GameManager.Instance.CurrentState != GameState.Playing) return;

        if (Keyboard.current[interactionKey].wasPressedThisFrame)
        {
            CollectMedKit();
        }
    }

    private void CollectMedKit()
    {
        bool healed = GameManager.Instance.HealPlayer(healAmount);

        if (!healed)
        {
            Debug.Log("Player is already at full health.");
            return;
        }

        collected = true;

        if (PageUIManager.Instance != null)
        {
            PageUIManager.Instance.HidePrompt();
        }

        if (audioSource != null && pickupSound != null)
        {
            audioSource.PlayOneShot(pickupSound, pickupVolume);
        }

        gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.CompareTag("MainCamera"))
        {
            playerNearby = true;

            if (PageUIManager.Instance != null)
            {
                PageUIManager.Instance.ShowPrompt($"Press {interactionKey} to pick up");
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("MainCamera"))
        {
            playerNearby = false;

            if (PageUIManager.Instance != null)
            {
                PageUIManager.Instance.HidePrompt();
            }
        }
    }
}