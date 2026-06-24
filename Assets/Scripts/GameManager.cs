using System;
using System.Collections;
using UnityEngine;
using Unity.AI.Navigation;
using UnityEngine.SceneManagement;

/* GameManager is a singleton class that manages the overall game state, player progress, 
 * and interactions between different game systems.
 * It handles the game flow from generating the level to tracking player health and page collection, 
 * and determining win/loss conditions.
 */

// GameState enum defines the different states the game can be in, such as Generating, Playing, Won, and Lost.
// This is helpful for controlling game logic and ensuring that certain actions only happen in the appropriate states
// (e.g., you can't collect pages or take damage if the game is not in the Playing state).
public enum GameState
{
    Generating,
    Playing,
    Won,
    Lost,
    Paused
}

public class GameManager : MonoBehaviour
{
    
    public static GameManager Instance { get; private set; }

    [Header("Game State")]
    [SerializeField] private GameState currentState;

    [Header("Managers")]
    [SerializeField] private GridGenerator gridGenerator;
    [SerializeField] private MonsterSpawner monsterSpawner;
    [SerializeField] private NavMeshSurface navMeshSurface;

    [Header("Page Goal")]
    [SerializeField] private int pagesRequiredToWin = 8;

    [Header("Player Health")]
    [SerializeField] private int maxHealth = 3;
    private int currentHealth;

    private int collectedPages;
    public GameState CurrentState => currentState;
    public int CollectedPages => collectedPages;
    public int PagesRequiredToWin => pagesRequiredToWin;
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public GameObject hands;
    public Camera cam;
    private NaturalCameraMovement movement;
    public Canvas RedDeath;



    // Awake is called when script is being loaded, it also ensures there is only one instance of GameManager
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        movement = cam.GetComponent<NaturalCameraMovement>();
    }

    // Initializes the game state and starts game logic
    private void Start()
    {
        StartGame();

    }

    /* sets initial values for collected pages and player health, changes state to generating, 
     * calls methods to generate the grid,
     * build the nav mesh, and spawn monsters, then changes state to playing */
    private void StartGame() 
    {
        // Grabs the page count from the Main Menu. 
        // We use a fallback of 8 just in case you test the gameplay scene directly in the Editor without loading the menu first!
        if (MainMenuManager.PagesRequiredForSession > 0)
        {
            pagesRequiredToWin = MainMenuManager.PagesRequiredForSession;
        }
        

        collectedPages = 0;
        currentHealth = maxHealth;

        ChangeState(GameState.Generating);

        if (gridGenerator != null)
        {
            gridGenerator.GenerateGrid();
        }

        if (navMeshSurface != null)
        {
            navMeshSurface.BuildNavMesh();
        }

        if (monsterSpawner != null)
        {
            monsterSpawner.SpawnMonsters();
        }

        ChangeState(GameState.Playing);
    }

    // Called when player collects a page, updates the count and checks for win condition
    public void CollectPage()
    {
        if (currentState != GameState.Playing) return;
        AudioManager.Instance.PlayPagePickupSound();

        collectedPages++;
        Debug.Log($"Page collected! Total: {collectedPages}/{pagesRequiredToWin}");

        if (collectedPages >= pagesRequiredToWin)
        {
            WinGame();
        }
    }

    // Called when player takes damage, updates health and checks for lose condition, will eventually hook up to UI
    public void TakeDamage()
    {
        if (currentState != GameState.Playing) return;
        currentHealth--;

        Debug.Log($"Player took damage! Current Health: {currentHealth}/{maxHealth}");
        if (currentHealth <= 0)
        {
            LoseGame();
        }
    }

    // This is bool to make sure we don't heal the player above max health,
    // and also to prevent healing if the game is not in the playing state
    public bool HealPlayer(int healAmount)
    {
        if (currentState != GameState.Playing) return false;

        if (currentHealth >= maxHealth)
        {
            Debug.Log("Player is already at full health.");
            return false;
        }

        currentHealth += healAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log($"Player healed! Current Health: {currentHealth}/{maxHealth}");

        return true;
    }

    // Called when player runs out of health, changes game state to lost and logs game over message
    public void LoseGame()
    {
        if (currentState != GameState.Playing) return;
        DeathSequence();
        AudioManager.Instance.PlayGameOverSound(); 
        ChangeState(GameState.Lost);
        Debug.Log("Game Over! You were caught by the monster.");
    }

    // Called when player collects enough pages, changes game state to won and logs victory message
    public void WinGame()
    {
        if (currentState != GameState.Playing) return;

        ChangeState(GameState.Won);
        Debug.Log("Player Has Won");
    }

    public void DeathSequence()
    {
        movement.enabled = false;
        Time.timeScale = 0;
        hands.SetActive(true);
        Animator anim = hands.GetComponent<Animator>();
        anim.SetTrigger("Death");
    }

    public void endDeath()
    {
        Debug.Log("End death from gamemanager script");
        Time.timeScale = 1;
        StartCoroutine(NeckSnap(cam.transform));

        RedDeath.gameObject.SetActive(true);
        AudioManager.Instance.PlayFlatline();
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        
    }
    
    public IEnumerator NeckSnap(Transform cam)
    {
        float total = 0f;
        float duration = 0.25f; // fast and violent
        float snapAngle = 80f;

        while (total < duration)
        {
            total += Time.deltaTime;
            float t = total / duration;

            // Ease-out curve with overshoot
            float overshoot = Mathf.Sin(t * Mathf.PI) * 15f; // 15° overshoot
            float angle = Mathf.Lerp(0, snapAngle, t) + overshoot;

            cam.localRotation = Quaternion.Euler(
                cam.localEulerAngles.x,
                cam.localEulerAngles.y,
                angle
            );

            yield return null;
        }

        // Lock final angle
        cam.localRotation = Quaternion.Euler(
            cam.localEulerAngles.x,
            cam.localEulerAngles.y,
            snapAngle
        );
    }

    public void Reset()
    {
        StartCoroutine(ResetGameSmooth());
    }
    public IEnumerator ResetGameSmooth()
    {
        // fade out UI, audio, etc.
        yield return new WaitForSeconds(0.5f);

        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public GameState getGameState()
    {
        return currentState;
    }

    public void PauseGame()
    {
        if (currentState != GameState.Playing) return;
        Time.timeScale = 0;
        ChangeState(GameState.Paused);
        movement.enabled = false;
        PageUIManager.Instance.OpenJournal();
    }

    public void ResumeGame()
    {
        if (currentState != GameState.Paused) return;
        Time.timeScale = 1;
        ChangeState(GameState.Playing);
        movement.enabled = true;
        PageUIManager.Instance.ClosePage();
    }
    



    // Helper method to change the game state and log the new state
    private void ChangeState(GameState newState)
    {
        currentState = newState;
        Debug.Log($"Game State changed to: {currentState}");
    }

}
