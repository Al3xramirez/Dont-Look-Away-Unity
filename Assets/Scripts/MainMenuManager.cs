using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    // A globally accessible static variable to hold the chosen settings
    public static bool ShowArrowForSession { get; private set; } = true;
    public static float HideDistanceForSession { get; private set; } = 5f;
    public static float MonsterStartSpeedForSession { get; private set; } = 5f;
    public static float MonsterEscalationSpeedForSession { get; private set; } = 6f;
    public static float MonsterLookTooLongTimeForSession { get; private set; } = 3f;
    public static int MaxMonstersForSession { get; private set; } = 0;
    public static int PagesRequiredForSession { get; private set; } = 7;

    public bool firstTime;

    [Header("Scene Setup")]
    [Tooltip("Name of the gameplay scene to load.")]
    [SerializeField] private string gameplaySceneNameName = "GameplayScene";

    [Header("UI Button References")]
    [Tooltip("Drag the Easy Button GameObject here.")]
    [SerializeField] private GameObject easyButton;
    [Tooltip("Drag the Super Easy Button GameObject here.")]
    [SerializeField] private GameObject superEasyButton;
    [Tooltip("Drag the Hard Button GameObject here.")]
    [SerializeField] private GameObject hardModeButton;
    [Tooltip("Drag the Laughing Text Here Button GameObject here.")]
    [SerializeField] private GameObject HaHa;
    [SerializeField] private AudioSource HaHaSound;
    [SerializeField] private GameObject HaHaButton;


    [Header("Unlock Thresholds")]
    [SerializeField] private int normalPlaysRequired = 5;
    [SerializeField] private int easyPlaysRequired = 10;
    [SerializeField] private int vEasyPlaysRequired = 1;

    [Header("Menu Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject howToPlayPanel;

    // Keys used to save/load data from PlayerPrefs
    private const string NormalPlaysKey = "NormalPlaysCount";
    private const string EasyPlaysKey = "EasyPlaysCount";
    private const string vEasyPlaysKey = "vEasyPlaysCount";

    public static string CurrentDifficultyMode { get; private set; } = "Normal";

    private void Start()
    {
        CheckAndUnlockModes();
        mainMenuPanel.SetActive(true);
        howToPlayPanel.SetActive(false);
        if (!PlayerPrefs.HasKey("hasPlayed"))
            OpenHowToPlay();
        PlayerPrefs.SetString("hasPlayed", "yes");
    }

    private void CheckAndUnlockModes()
    {
        // Fetch how many times Normal and Easy have been played
        int normalPlays = PlayerPrefs.GetInt(NormalPlaysKey, 0);
        int easyPlays = PlayerPrefs.GetInt(EasyPlaysKey, 0);
        int vEasyPlays = PlayerPrefs.GetInt(vEasyPlaysKey, 0);

        // Easy mode is visible if Normal has been played enough times
        if (easyButton != null)
        {
            easyButton.SetActive(normalPlays >= normalPlaysRequired);
        }

        // Super Easy mode is visible if Easy has been played enough times
        if (superEasyButton != null)
        {
            superEasyButton.SetActive(easyPlays >= easyPlaysRequired);
        }
        if (HaHaButton != null)
        {
            HaHaButton.SetActive(vEasyPlays >= vEasyPlaysRequired);
        }
        // Hard mode is only visible if the player has won Normal mode
        if (hardModeButton != null)
        {
            bool hasWonNormal = PlayerPrefs.GetInt("NormalWon", 0) == 1;
            hardModeButton.SetActive(hasWonNormal);
        }
    }

    // Call this method from your Normal Button (Old Hard settings)
    public void SelectNormalMode()
    {
        // Increment Normal play count
        int currentPlays = PlayerPrefs.GetInt(NormalPlaysKey, 0);
        PlayerPrefs.SetInt(NormalPlaysKey, currentPlays + 1);
        PlayerPrefs.Save();

        //SetDifficultyAndLoad parameters: (ModeName, showArrow, hideDistance, monsterStartSpeed, monsterEscalationSpeed, monsterLookTooLongTime, maxMonsters, pagesRequired)
        SetDifficultyAndLoad("Normal", false, 0f, 5.5f, 6f, 3f, 5, 7);
    }

    // Call this method from your Easy Button (Old Medium settings)
    public void SelectEasyMode()
    {
        // Increment Easy play count
        int currentPlays = PlayerPrefs.GetInt(EasyPlaysKey, 0);
        PlayerPrefs.SetInt(EasyPlaysKey, currentPlays + 1);
        PlayerPrefs.Save();

        //SetDifficultyAndLoad parameters: (ModeName, showArrow, hideDistance, monsterStartSpeed, monsterEscalationSpeed, monsterLookTooLongTime, maxMonsters, pagesRequired)
        SetDifficultyAndLoad("Easy", true, 80f, 4f, 5f, 4f, 3, 7); 
    }

    // Call this method from your Super Easy Button (Old Easy settings)
    public void SelectSuperEasyMode()
    {
        int currentPlays = PlayerPrefs.GetInt(vEasyPlaysKey, 0);
        PlayerPrefs.SetInt(vEasyPlaysKey, currentPlays + 1);
        PlayerPrefs.Save();
        // Super Easy doesn't unlock anything else, so we just load
        //SetDifficultyAndLoad parameters: (ModeName, showArrow, hideDistance, monsterStartSpeed, monsterEscalationSpeed, monsterLookTooLongTime, maxMonsters, pagesRequired)
        SetDifficultyAndLoad("Super Easy", true, 15f, 4f, 5f, 5f, 2, 7);
    }

    public void SelectHardMode()
{
        //SetDifficultyAndLoad parameters: (ModeName, showArrow, hideDistance, monsterStartSpeed, monsterEscalationSpeed, monsterLookTooLongTime, maxMonsters, pagesRequired)
        SetDifficultyAndLoad("Hard", false, 0f, 6f, 8f, 2f, 7, 8); 
}

    private void SetDifficultyAndLoad(
        string modeName,
        bool showArrow,
        float hideDistance,
        float monsterStartSpeed,
        float monsterEscalationSpeed,
        float monsterLookTooLongTime,
        int maxMonsters,
        int pagesRequired)
    {
        CurrentDifficultyMode = modeName;
        ShowArrowForSession = showArrow;
        HideDistanceForSession = hideDistance;

        MonsterStartSpeedForSession = monsterStartSpeed;
        MonsterEscalationSpeedForSession = monsterEscalationSpeed;
        MonsterLookTooLongTimeForSession = monsterLookTooLongTime;
        MaxMonstersForSession = maxMonsters;

        PagesRequiredForSession = pagesRequired;

        SceneManager.LoadScene(gameplaySceneNameName);
    }

    // Helper: Right-click the component in the Inspector to reset play data for testing
    [ContextMenu("Reset Unlock Progress")]
    public void ResetUnlockProgress()
{
    PlayerPrefs.DeleteKey(NormalPlaysKey);
    PlayerPrefs.DeleteKey(EasyPlaysKey);
    PlayerPrefs.DeleteKey(vEasyPlaysKey);
    PlayerPrefs.DeleteKey("hasPlayed");
    
    // THIS is the crucial line that makes sure the Hard Mode win is erased!
    PlayerPrefs.DeleteKey("NormalWon"); 
    
    PlayerPrefs.Save();
    Debug.Log("Play counts and wins have been reset!");
    
    // Re-check the buttons, which should now all turn off except Normal
    CheckAndUnlockModes(); 
}

    public void OpenHowToPlay()
    {
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(false);
        }

        if (howToPlayPanel != null)
        {
            howToPlayPanel.SetActive(true);
        }
    }

    public void CloseHowToPlay()
    {
        if (howToPlayPanel != null)
        {
            howToPlayPanel.SetActive(false);
        }

        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
        }
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    public async void Laugh()
    {
        HaHa.SetActive(true);
        HaHaSound.Play();
        await Task.Delay(1600); 
        HaHa.SetActive(false);
    }
}