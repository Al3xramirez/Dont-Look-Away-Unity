using UnityEngine;
/* PageStoryManager is responsible for managing the story content of the pages in the game. 
 * It holds an ordered list of story pages, each with a title and text content, 
 * and provides a method to retrieve the next page in the sequence when a page is collected.
 * This allows the game to present a narrative that unfolds as the player collects more pages.
 */
public class PageStoryManager : MonoBehaviour
{
    public static PageStoryManager Instance { get; private set; }

    // A class representing a single story page, with a title and text content
    [System.Serializable]
    public class StoryPage
    {
        public string title;

        [TextArea(4, 12)]
        public string text;
    }
    // An ordered list of story pages that will be presented to the player as they collect pages in the game
    [Header("Story Pages In Order")]
    [SerializeField] private StoryPage[] storyPages;

    private int nextPageIndex = 0;

    // called when the script instance is being loaded, it ensures there is only one instance of PageStoryManager
    private void Awake()
    {
        Instance = this;
    }

    // This method is called by the game manager whenever a page is collected,
    // and returns the next story page in the sequence to be displayed to the player
    public StoryPage GetNextStoryPage()
    {
        if (storyPages == null || storyPages.Length == 0)
        {
            Debug.LogWarning("No story pages assigned.");
            return null;
        }

        if (nextPageIndex >= storyPages.Length)
        {
            Debug.LogWarning("No more story pages left.");
            return storyPages[storyPages.Length - 1];
        }

        StoryPage page = storyPages[nextPageIndex];
        nextPageIndex++;

        return page;
    }
}