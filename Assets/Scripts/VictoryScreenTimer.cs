using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class VictoryScreenTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    [Tooltip("How many seconds to stay on the victory screen before loading the menu.")]
    [SerializeField] private float timeBeforeReturn = 60f;

    [Tooltip("The name of your Main Menu scene (Scene 1).")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private void Start()
    {
        // 1. Check if the player just beat the game on Normal mode
        if (MainMenuManager.CurrentDifficultyMode == "Normal")
        {
            // Save the win to unlock Hard mode!
            PlayerPrefs.SetInt("NormalWon", 1);
            PlayerPrefs.Save();
            Debug.Log("Normal mode completed! Hard mode unlocked.");
        }

        // 2. Start the timer to return to the main menu
        StartCoroutine(ReturnToMenuRoutine());
    }

    private IEnumerator ReturnToMenuRoutine()
    {
        // Wait for the specified number of seconds
        yield return new WaitForSeconds(timeBeforeReturn);

        // Load Scene 1
        SceneManager.LoadScene(mainMenuSceneName);
    }
}