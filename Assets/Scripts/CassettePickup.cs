using UnityEngine;
using UnityEngine.InputSystem;
/* CassettePickup allows the player to interact with a cassette object in the game world. 
 * When the player approaches the cassette and presses the specified interaction key, an audio clip will play. 
 * The cassette can be set to only play once, and optionally hide itself after being played. 
 * The script also manages UI prompts to guide the player on how to interact with the cassette.
 *
 */
[RequireComponent(typeof(Collider))]
public class CassettePickup : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private string playerTag = "MainCamera";
    [SerializeField] private Key interactionKey = Key.E;
    [SerializeField] private bool onlyPlayOnce = true;

    [Header("Cassette Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip cassetteClip;
    [Range(0f, 1f)]
    [SerializeField] private float volume = 1f;

    [Header("After Playing")]
    [SerializeField] private bool hideCassetteAfterPlaying = false;

    private bool playerNearby = false;
    private bool hasPlayed = false;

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

        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.loop = false;
        }
    }

    // Makes sure the player is nearby, the game is in the correct state, and the cassette hasn't already been played 
    private void Update()
    {
        if (!playerNearby) return;
        if (GameManager.Instance == null) return;
        if (GameManager.Instance.CurrentState != GameState.Playing) return;

        if (onlyPlayOnce && hasPlayed) return;

        if (Keyboard.current[interactionKey].wasPressedThisFrame)
        {
            PlayCassette();
        }
    }

    // Handles the logic for playing the cassette audio, updating the UI, and optionally hiding the cassette after playing.
    private void PlayCassette()
    {
        if (audioSource == null || cassetteClip == null) return;

        hasPlayed = true;

        if (PageUIManager.Instance != null)
        {
            PageUIManager.Instance.HidePrompt();
        }

        audioSource.clip = cassetteClip;
        audioSource.volume = volume;
        audioSource.Play();

        if (hideCassetteAfterPlaying)
        {
            Renderer renderer = GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.enabled = false;
            }

            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                col.enabled = false;
            }
        }

        Debug.Log($"Cassette playing: {cassetteClip.name}");
    }
    // Detects when the player enters the trigger area of the cassette, updates the playerNearby flag, and shows a UI prompt to interact with the cassette.
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;
        if (onlyPlayOnce && hasPlayed) return;

        playerNearby = true;

        if (PageUIManager.Instance != null)
        {
            PageUIManager.Instance.ShowPrompt($"Press {interactionKey} to play cassette");
        }
    }

    // Detects when the player exits the trigger area of the cassette, updates the playerNearby flag, and hides the UI prompt.
    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        playerNearby = false;

        if (PageUIManager.Instance != null)
        {
            PageUIManager.Instance.HidePrompt();
        }
    }
}