using UnityEngine;
using UnityEngine.UI;

/* HealthUI is responsible for updating the health display on the UI based on the player's current health.
 * It listens for changes in the player's health and updates the displayed sprite accordingly.
 * If the player's health drops to 0 or below, it hides the health image.
 */

public class HealthUI : MonoBehaviour
{
    [Header("UI Image")]
    [SerializeField] private Image healthImage;

    [Header("Health Sprites")]
    [SerializeField] private Sprite fullHealthSprite;
    [SerializeField] private Sprite twoHealthSprite;
    [SerializeField] private Sprite oneHealthSprite;

    private int lastHealth = -1;

    // Start is called before the first frame update, it initializes the health UI based on the current health of the player.
    void Start()
    {
        UpdateHealthUI();

    }
    // Update is called once per frame, it checks for changes in the player's health and updates the UI accordingly.
    void Update()
    {
        UpdateHealthUI();
    }

    // Checks the player's current health and updates the health image sprite based on the health level
    void UpdateHealthUI()
    {
        if (GameManager.Instance == null || healthImage == null) return;

        int currentHealth = GameManager.Instance.CurrentHealth;

        if (currentHealth == lastHealth) return; // No change in health, skip update

        if (currentHealth == 3)
        {
            healthImage.enabled = false;

        }
        else if (currentHealth == 2)
        {
            healthImage.sprite = oneHealthSprite;
            healthImage.enabled = true;
        }
        else if (currentHealth == 1)
        {
            healthImage.sprite = twoHealthSprite;
            healthImage.enabled = true;
        }
        else if (currentHealth <= 0)
        {
            healthImage.sprite = fullHealthSprite;
            healthImage.enabled = true;
        }
    }

}
