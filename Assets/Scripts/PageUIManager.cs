using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/* PageUIManager is responsible for managing all UI elements related to pages in the game, 
 * including the page counter, prompts for collecting pages, and the display of page content when collected.
 */
public class PageUIManager : MonoBehaviour
{
    public static PageUIManager Instance { get; private set; }

    // UI element for showing how many pages have been collected out of the total required to win
    [Header("Page Counter")]
    [SerializeField] private TMP_Text pageCounterText;

    // "Press [E] to collect page" prompt when player is near a page
    [Header("Page Prompt")]
    [SerializeField] private GameObject pagePrompt;
    [SerializeField] private TMP_Text pagePromptText;

    // UI elements for displaying the page content when collected
    [Header("Page Display")]
    [SerializeField] private GameObject pageDisplay;
    [SerializeField] private GameObject howTo;
    [SerializeField] private TMP_Text pageTitleText;
    [SerializeField] private TMP_Text pageContentText;

    [Header("Page Navigation Text")]
    [SerializeField] private TMP_Text pageNavigationText;

    [Header("Player Control")]
    [SerializeField] private NaturalCameraMovement playerMovement;

    private bool pageOpen;
    private List<string> collectedPageTitles = new List<string>();
    private List<string> collectedPageContents = new List<string>();
    private int currentPageIndex = 0;
    private bool triggerPageEventOnClose = false;
    private int pendingPageEventNumber = 0;
    private bool howDisplay = false;

    // called when the script instance is being loaded, it ensures there is only one instance of PageUIManager
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    // calls when the script is enabled, it initializes the page counter,
    // hides any prompts,
    // and ensures the page display is closed at the start of the game
    private void Start()
    {
        RefreshPageCounter();
        HidePrompt();
        ClosePage();
    }

    // checks for player input to open or close the page display,
    // and to navigate between collected pages when the display is open.
    private void Update()
    {
        if (pageOpen)
        {
            if (Keyboard.current[Key.Escape].wasPressedThisFrame)
            {
                if (GameManager.Instance.getGameState() == GameState.Won)
                {
                    SceneManager.LoadScene(2);
                }
                else
                {
                    ClosePage();
                }
            }

            
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (GameManager.Instance.getGameState() == GameState.Playing)
                {
                    GameManager.Instance.PauseGame();
                    if(GameManager.Instance.CollectedPages == 0)
                        howTo.SetActive(true);
                }
                else
                {
                    GameManager.Instance.ResumeGame();
                    if(GameManager.Instance.CollectedPages == 0)
                        howTo.SetActive(false);
                }
            }
        }
        
        if (Keyboard.current[Key.K].wasPressedThisFrame)
        {
            ShowPreviousCollectedPage();
        }

        if (Keyboard.current[Key.L].wasPressedThisFrame)
        {
            ShowNextCollectedPage();
        }

        RefreshPageCounter();

    }

    // updates the page counter text to reflect the current number of pages collected and the total required to win, it retrieves this information from the GameManager instance
    public void RefreshPageCounter()
    {
        if (GameManager.Instance == null) return;
        pageCounterText.text = $"{GameManager.Instance.CollectedPages}/{GameManager.Instance.PagesRequiredToWin}";
    }

    // shows the prompt for collecting page
    public void ShowPrompt(string prompt)
    {
        pagePrompt.SetActive(true);
        pagePromptText.text = prompt;
    }

    // hides the prompt for collecting page
    public void HidePrompt()
    {
        pagePrompt.SetActive(false);
    }

    // opens the page display with the given title and content, it also unlocks the cursor and makes it visible for reading the page content
    public void OpenPage(string title, string content)
    {
        AddCollectedPage(title, content);

        pageOpen = true;

        if (pageDisplay != null)
        {
            pageDisplay.SetActive(true);
        }

        ShowCurrentCollectedPage();

        // Cursor.lockState = CursorLockMode.None;
        // Cursor.visible = true;
    }

    // opens the page display to show the currently collected pages,
    // it also unlocks the cursor and makes it visible for reading the page content
    public void OpenJournal()
    {
        if (collectedPageContents.Count == 0) return;

        if(GameManager.Instance.getGameState() != GameState.Paused) pageOpen = true;

        if (pageDisplay != null)
        {
            pageDisplay.SetActive(true);
        }

        ShowCurrentCollectedPage();

        // Cursor.lockState = CursorLockMode.None;
        // Cursor.visible = true;
    }

    // closes the page display, it also locks the cursor and makes it invisible to return control back to the player for movement and interaction
    public void ClosePage()
    {
        pageOpen = false;

        if (pageDisplay != null)
        {
            pageDisplay.SetActive(false);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (triggerPageEventOnClose)
        {
            triggerPageEventOnClose = false;

            if (PageEventManager.Instance != null)
            {
                PageEventManager.Instance.TriggerPageEvents(pendingPageEventNumber);
            }

            pendingPageEventNumber = 0;
        }
    }

    // adds the collected page's title and content to the respective lists,
    // and updates the current page index to the newly collected page
    private void AddCollectedPage(string title, string content)
    {
        collectedPageTitles.Add(title);
        collectedPageContents.Add(content);

        currentPageIndex = collectedPageContents.Count - 1;
    }

    // updates the page display to show the title and content of the currently indexed collected page
    private void ShowCurrentCollectedPage()
    {
        if (collectedPageContents.Count == 0) return;

        if (pageTitleText != null)
        {
            pageTitleText.text = collectedPageTitles[currentPageIndex];
        }

        if (pageContentText != null)
        {
            pageContentText.text = collectedPageContents[currentPageIndex];
        }

        if (pageNavigationText != null)
        {
            pageNavigationText.text = $"{currentPageIndex + 1}/{GameManager.Instance.PagesRequiredToWin}";
        }
    }

    // updates the page display to show the next collected page in the list,
    // it wraps around to the first page if currently at the last page
    public void ShowNextCollectedPage()
    {
        if (collectedPageContents.Count == 0) return;

        currentPageIndex++;

        if (currentPageIndex >= collectedPageContents.Count)
        {
            currentPageIndex = 0;
        }

        ShowCurrentCollectedPage();
    }

    // updates the page display to show the previous collected page in the list
    public void ShowPreviousCollectedPage()
    {
        if (collectedPageContents.Count == 0) return;

        currentPageIndex--;

        if (currentPageIndex < 0)
        {
            currentPageIndex = collectedPageContents.Count - 1;
        }

        ShowCurrentCollectedPage();
    }

    public void PreparePageEventAfterClose(int pageNumber)
    {
        triggerPageEventOnClose = true;
        pendingPageEventNumber = pageNumber;
    }
}