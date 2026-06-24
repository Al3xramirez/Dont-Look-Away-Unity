using UnityEngine;
using UnityEngine.SceneManagement;

public class SecretCodeLoader : MonoBehaviour
{
    [Header("Secret Code Settings")]
    [Tooltip("The code the player needs to type (keep it lowercase here).")]
    [SerializeField]
    private string secretCode = "secret";
    [SerializeField]
    private string playerSpeedCode = "secret";
    [SerializeField]
    private string resetPreferencesCode = "secret";

    [Tooltip("The name of the scene to load.")] [SerializeField]
    private string sceneToLoad = "SecretScene";

    [Tooltip("How many seconds the player has to finish typing the code.")] [SerializeField]
    private float timeLimit = 5f;

    [SerializeField] private NaturalCameraMovement player;

// Tracks what the player is currently typing
    private string currentInput = "";
    // Tracks the time remaining
    private float timer = 0f;
    
    private void Update()
    {
        // Read any keys the player pressed this exact frame
        string newText = Input.inputString;
        
        if (!string.IsNullOrEmpty(newText))
        {
            // If this is the very first letter typed, start the 5-second timer
            if (currentInput.Length == 0)
            {
                timer = timeLimit;
            }

            // Add the new keystrokes to our tracked string.
            // We use ToLower() so it ignores Caps Lock or Shift-key presses.
            currentInput += newText.ToLower();

            // Check if the tracked string contains the secret code
            if (currentInput.Contains(secretCode.ToLower()))
            {
                // They successfully typed the code within the time limit!
                currentInput = ""; // Reset the tracking string just to be safe
                SceneManager.LoadScene(sceneToLoad);
            }
            else if (currentInput.Contains(playerSpeedCode.ToLower()))
            {
                SuperPowers();
            }
            else if (currentInput.Contains(resetPreferencesCode.ToLower()))
            {
                ResetAllPrefs();
            }
        }

        // If the player has started typing, count down the timer
        if (currentInput.Length > 0)
        {
            timer -= Time.deltaTime;
            
            // If the timer hits zero, wipe the tracked string so they have to start over
            if (timer <= 0f)
            {
                currentInput = "";
            }
        }
    }
    
    public void ResetAllPrefs()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }

    public void SuperPowers()
    {
        player.Cheat(15f,2.5f);
    }
    
    
}
