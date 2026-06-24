using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class QButtonHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject targetObject; // The GameObject to activate on click
    [SerializeField] private Image fadeImage;          // Fullscreen UI Image used for fading

    [Header("Hold Settings")]
    [SerializeField] private float maxHoldTime = 5.0f; // Time required to hold to change scene
    [SerializeField] private float decayRate = 1.5f;   // How fast the progress drains when released

    [Header("Inactivity Settings")]
    [SerializeField] private float maxInactiveTime = 5.0f; // Time with no input before the object disappears

    private float holdTimer = 0f;
    private float inactiveTimer = 0f;
    private bool isActivated = false;

    void Start()
    {
        // Ensure everything is in its starting state
        if (targetObject != null) targetObject.SetActive(false);
        if (fadeImage != null) SetFadeAlpha(0f);
    }

    void Update()
    {
        // 1. First Click: Activate the target game object
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (!isActivated)
            {
                isActivated = true;
                if (targetObject != null) targetObject.SetActive(true);
                inactiveTimer = 0f; // Reset inactivity on initial open
            }
        }

        // 2. Handle holding, fading, and inactivity if activated
        if (isActivated)
        {
            if (Input.GetKey(KeyCode.Q))
            {
                // Progress builds up while holding
                holdTimer += Time.unscaledDeltaTime;
                
                // Reset inactivity timer because they are actively pressing the button
                inactiveTimer = 0f;
            }
            else
            {
                // Smooth abort: Progress decays over time when released
                holdTimer -= Time.unscaledDeltaTime * decayRate;
        
                // To prevent snappy cuts, only start counting inactivity 
                // AFTER the screen has completely finished fading back to normal
                if (holdTimer <= 0f)
                {
                    inactiveTimer += Time.unscaledDeltaTime;
                }
                else
                {
                    inactiveTimer = 0f; // Keep resetting while it's still fading out
                }
            }
        
            // Clamp the hold timer so it stays between 0 and 5 seconds
            holdTimer = Mathf.Clamp(holdTimer, 0f, maxHoldTime);
        
            // 3. Dynamic Fading: Alpha is tied perfectly to the current hold progress
            float progressPercentage = holdTimer / maxHoldTime;
            SetFadeAlpha(progressPercentage);
        
            // 4. Trigger Scene Change when holding reaches max time
            if (holdTimer >= maxHoldTime)
            {
                GameManager.Instance.ResumeGame();
                SceneManager.LoadScene(0); 
                return; // Stop execution here since we are changing scenes
            }
        
            // 5. Auto-Deactivate due to inactivity
            if (inactiveTimer >= maxInactiveTime)
            {
                ResetSystem();
            }
        }
    }

    // Helper method to completely reset everything back to the hidden state
    private void ResetSystem()
    {
        
        isActivated = false;
        holdTimer = 0f;
        inactiveTimer = 0f;
        
        
        if (targetObject != null) targetObject.SetActive(false);
        SetFadeAlpha(0f);
    }

    // Helper method to update the fade image alpha cleanly
    private void SetFadeAlpha(float alpha)
    {
        if (fadeImage != null)
        {
            Color color = fadeImage.color;
            color.a = alpha;
            fadeImage.color = color;
        }
    }
}