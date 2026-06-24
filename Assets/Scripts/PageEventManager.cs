using System.Collections;
using UnityEngine;
using UnityEngine.UI;
/* PageEventManager is responsible for triggering specific events when the player collects pages. 
 * Each page collected can trigger a different scare or atmospheric effect, such as spawning an alien, playing sounds, etc.
 * This class uses a singleton pattern to allow other scripts to easily access it and trigger events based on the number of pages collected.
 */
public class PageEventManager : MonoBehaviour
{

    public static PageEventManager Instance { get; private set; }

    [Header("Scare Objects")]
    [SerializeField] private MonsterSpawner monsterSpawner;
    [SerializeField] private GameObject alienPrefab;
    [SerializeField] private Transform playerCamera;

    [SerializeField] private Image screenFlash;
    private Coroutine flashCoroutine;


    [Header("Scare Settings")]
    [SerializeField] private MonsterEscalationManager monsterEscalationManager;
    [SerializeField] private float spawnDistance = 4f;
    [SerializeField] private float flashInTime = 0.1f;
    [SerializeField] private float flashOutTime = 0.1f;
    [Range(0f, 1f)]
    [SerializeField] private float flashMaxAlpha = 0.8f;
    [SerializeField] private int flashCount = 10;
    [SerializeField] private float timeBetweenFlashes = 0.1f;
    [SerializeField] private Material redSkyboxMaterial;

    [Header("MonsterEscaltation Flash Setting")]
    [SerializeField] private float escalationFlashInTime = 0.03f;
    [SerializeField] private float escalationFlashOutTime = 0.04f;
    [SerializeField] private int escalationFlashCount = 2;
    [SerializeField] private float escalationTimeBetweenFlashes = 0.03f;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Color startingCameraBackgroundColor = Color.gray;
    [SerializeField] private Color redCameraBackgroundColor = new Color(0.35f, 0.02f, 0.02f);

    [Header("Scare Sounds")]
    [SerializeField] private AudioClip scareSound;
    [SerializeField] private AudioClip jumpscareSound;
    [SerializeField] private AudioClip whisperSound;
    [SerializeField] private AudioClip leafCrunchSound;
    [SerializeField] private AudioClip staticSound;
    [SerializeField] private AudioClip skyChangingSound;
    [SerializeField] private AudioSource audioSource;

    [Header("Scare Sound Volumes")]
    [SerializeField][Range(0f, 1f)] private float scareVolume = 0.5f;
    [SerializeField][Range(0f, 1f)] private float jumpscareVolume = 0.8f;
    [SerializeField][Range(0f, 1f)] private float whisperVolume = 0.4f;
    [SerializeField][Range(0f, 1f)] private float leafCrunchVolume = 0.6f;
    [SerializeField][Range(0f, 1f)] private float staticVolume = 0.5f;
    [SerializeField][Range(0f, 1f)] private float skyChangingVolume = 0.7f;

    private Color pageThreeAmbientColor = new Color(0.45f, 0.05f, 0.05f);
    private Color pageThreeFogColor = new Color(0.35f, 0.02f, 0.02f);
    private float pageThreeFogDensity = 0.10f;

    private void Awake() {

        Instance = this;
    }

    private void Start()
    {
        SetFlashAlpha(0f);

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera != null)
        {
            mainCamera.backgroundColor = startingCameraBackgroundColor;
        }
    }

    // This method is called by the game manager whenever a page is collected, and triggers events based off of the number of pages collected
    public void TriggerPageEvents(int pagesCollected)

    {

        if (pagesCollected == 1) 
        {
            PlayScareSound();

        }
        else if (pagesCollected == 2)
        {
            SpawnAlienToLeftOfPlayer();
            PlayJumpscareSound();

        }
        else if(pagesCollected == 3)
        {
            PlayStaticSound();
            PlayWhiteFlash();

        }
        else if (pagesCollected == 4)
        {
            monsterSpawner.SpawnSpecialMonsterNearPlayer();
            PlayLeafCrunchSound();

        }
        else if(pagesCollected == 5)
        {
            monsterEscalationManager.StartPageEscalation();
            PlayWhisperSound();

        }
        else if (pagesCollected == 6)
        {
            PlaySkyChangingSound();
            TurnSkyRed();
        }
        else if (pagesCollected == 7)
        {
            monsterSpawner.SpawnBookMonsterNearPlayer();
            //Timer to achieve last page?
        }
    }

    // ------- The methods below are the specific event implemntations for the pages -------

    private void SpawnAlienToLeftOfPlayer()
    {
        if (alienPrefab == null || playerCamera == null) return;

        Vector3 spawnPosition = playerCamera.position - playerCamera.right * spawnDistance;
        spawnPosition.y = playerCamera.position.y;

        GameObject alien = Instantiate(alienPrefab, spawnPosition, Quaternion.identity);

        alien.transform.LookAt(playerCamera);
    }

    private void PlayScareSound() 
    {
        if (scareSound != null && audioSource != null) 
        {
            audioSource.PlayOneShot(scareSound, scareVolume);
        }
    }

    private void PlayJumpscareSound() {

        if(jumpscareSound != null && audioSource != null) 
        {
            audioSource.PlayOneShot(jumpscareSound, jumpscareVolume);
        }
    }

    private void PlayWhisperSound() 
    {
        if (whisperSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(whisperSound, whisperVolume);
        }
    }

    private void PlayLeafCrunchSound() 
    {
        if (leafCrunchSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(leafCrunchSound, leafCrunchVolume);
        }
    }
    private void PlayStaticSound() 
    {
        if (staticSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(staticSound, staticVolume);
        }
    }

    private void PlaySkyChangingSound() 
    {
        if (skyChangingSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(skyChangingSound, skyChangingVolume);
        }
    }

    private void TurnSkyRed()
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = pageThreeAmbientColor;

        RenderSettings.fog = true;
        RenderSettings.fogColor = pageThreeFogColor;
        RenderSettings.fogDensity = pageThreeFogDensity;

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera != null)
        {
            mainCamera.backgroundColor = redCameraBackgroundColor;
        }
    }

    // These Methods are used for the white flash effect that happens on page 3
    private void PlayWhiteFlash()
    {
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }

        flashCoroutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        for (int i = 0; i < flashCount; i++)
        {
            float timer = 0f;

            // Flash in
            while (timer < flashInTime)
            {
                timer += Time.deltaTime;
                float alpha = Mathf.Lerp(0f, flashMaxAlpha, timer / flashInTime);
                SetFlashAlpha(alpha);
                yield return null;
            }

            timer = 0f;

            // Flash out
            while (timer < flashOutTime)
            {
                timer += Time.deltaTime;
                float alpha = Mathf.Lerp(flashMaxAlpha, 0f, timer / flashOutTime);
                SetFlashAlpha(alpha);
                yield return null;
            }

            SetFlashAlpha(0f);

            yield return new WaitForSeconds(timeBetweenFlashes);
        }

        SetFlashAlpha(0f);
    }

    private void SetFlashAlpha(float alpha)
    {
        if (screenFlash == null) return;

        Color color = screenFlash.color;
        color.a = alpha;
        screenFlash.color = color;
    }

    public void PlayWhiteFlashPublic() 
    {
        PlayWhiteFlash();
    }

    // These methods are used for the Monster Escalation Mechanic
    public void PlayEscalationWhiteFlash()
    {
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }

        flashCoroutine = StartCoroutine(EscalationFlashRoutine());
    }

    private IEnumerator EscalationFlashRoutine()
    {
        for (int i = 0; i < escalationFlashCount; i++)
        {
            float timer = 0f;

            // Flash in
            while (timer < escalationFlashInTime)
            {
                timer += Time.deltaTime;
                float alpha = Mathf.Lerp(0f, flashMaxAlpha, timer / escalationFlashInTime);
                SetFlashAlpha(alpha);
                yield return null;
            }

            timer = 0f;

            // Flash out
            while (timer < escalationFlashOutTime)
            {
                timer += Time.deltaTime;
                float alpha = Mathf.Lerp(flashMaxAlpha, 0f, timer / escalationFlashOutTime);
                SetFlashAlpha(alpha);
                yield return null;
            }

            SetFlashAlpha(0f);

            yield return new WaitForSeconds(escalationTimeBetweenFlashes);
        }

        SetFlashAlpha(0f);
    }

}
