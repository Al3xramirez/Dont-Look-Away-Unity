using UnityEngine;
using UnityEngine.InputSystem;

/* Pages is a component that can be attached to page objects in the game world. 
 * It handles player interaction with the page,  
 * including detecting when the player is nearby, showing prompts, and opening the page UI when collected.
 */

[RequireComponent(typeof(Collider))]
public class Pages : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private Key interactionKey = Key.E;

    private bool playerNearby;
    private bool collected;
    
    Renderer r ;
    Material mat;

    

    private void Awake()
    {
        r = GetComponent<Renderer>();
        mat = r.material;
        mat.EnableKeyword("_EMISSION");
        Color deepParchment = new Color(142f/255f, 122f/255f, 82f/255f);
        mat.SetColor("_EmissionColor", deepParchment * 1.2f);

    }

    // Reset is called when the component is first added or reset in the editor, it ensures the collider is set as a trigger for interaction
    private void Reset()
    {
        // Ensure the collider is set as a trigger for interaction
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    // OnValidate is called when the script is loaded or a value is changed in the inspector, it ensures the collider is set as a trigger for interaction
    private void OnValidate()
    {
        // Ensure the collider is set as a trigger for interaction
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }

    }

    // Update is called once per frame,
    // it checks for player input to collect the page when the player is nearby and the game is in the correct state
    private void Update()
    {
        if (collected) return;
        if(!playerNearby) return;
        if(GameManager.Instance == null) return;
        if(GameManager.Instance.CurrentState != GameState.Playing) return;

        if(Keyboard.current[interactionKey].wasPressedThisFrame)
        {
            CollectPage();
        }
    }

    // CollectPage handles the logic for when the player collects the page,
    private void CollectPage()
    {
        collected = true;

        if (PageUIManager.Instance != null)
        {
            PageUIManager.Instance.HidePrompt();

            if (PageStoryManager.Instance != null)
            {
                PageStoryManager.StoryPage storyPage = PageStoryManager.Instance.GetNextStoryPage();

                if (storyPage != null)
                {
                    PageUIManager.Instance.OpenPage(storyPage.title, storyPage.text);
                }
            }
        }

        GameManager.Instance.CollectPage();
        PageUIManager.Instance.PreparePageEventAfterClose(GameManager.Instance.CollectedPages);
        gameObject.SetActive(false);
    }

    // detects when the player enters the trigger area of the page,
    // it sets the playerNearby flag and shows a prompt to interact
    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;
        if (other.CompareTag("MainCamera"))
        {
            playerNearby = true;

            if(PageUIManager.Instance != null)
            {
                PageUIManager.Instance.ShowPrompt($"Press {interactionKey} to pick up");
            }
        }
    }

    // detects when the player exits the trigger area of the page
    private void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("MainCamera"))
        {
            playerNearby = false;
            if(PageUIManager.Instance != null)
            {
                PageUIManager.Instance.HidePrompt();
            }
        }
    }
}
