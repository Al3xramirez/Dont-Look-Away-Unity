using System.Collections.Generic; 
using UnityEngine; 

public class ObjectiveArrow3D : MonoBehaviour 
{ 
    [Header("Setup")] 
    [SerializeField] private Transform playerTransform; 
    [Tooltip("Assign the actual visual 3D model/mesh of the arrow here so it can be hidden/shown.")]
    [SerializeField] private GameObject arrowVisual;

    [Header("Arrow Controls")]
    [Tooltip("Master switch to turn the objective arrow system on or off.")]
    [SerializeField] private bool showArrow = true;

    [Tooltip("Distance from the page at which the arrow will disappear.")]
    [Range(0f, 50f)] [SerializeField] private float hideDistance = 5f;

    [Header("Scan Settings")] 
    [Tooltip("How often (in seconds) the arrow scans for pages if none are found yet.")] 
    [SerializeField] private float scanInterval = 1f; 

    private List<Pages> activePages = new List<Pages>(); 
    private Camera mainCamera; 
    private float nextScanTime = 0f; 

    void Start() 
    { 
        // --- NEW: Apply difficulty settings passed from the Main Menu ---
        ApplyDifficultySettings();

        mainCamera = Camera.main; 

        if (playerTransform == null) 
        { 
            GameObject player = GameObject.FindGameObjectWithTag("Player"); 
            if (player != null) playerTransform = player.transform; 
        } 

        if (arrowVisual == null)
        {
            arrowVisual = this.gameObject;
        }

        ScanMapForPages(); 
    } 

    private void ApplyDifficultySettings()
    {
        // Grabs the static data that was set by the Main Menu Manager before loading
        showArrow = MainMenuManager.ShowArrowForSession;
        hideDistance = MainMenuManager.HideDistanceForSession;
    }

    void Update() 
    { 
        if (!showArrow)
        {
            SetArrowVisibility(false);
            return;
        }

        if (activePages.Count == 0) 
        { 
            SetArrowVisibility(false); 

            if (Time.time >= nextScanTime) 
            { 
                ScanMapForPages(); 
                nextScanTime = Time.time + scanInterval; 
            } 
            return;  
        } 

        if (playerTransform == null) return; 

        Transform closestPage = GetClosestPage(); 

        if (closestPage != null) 
        { 
            float distanceToPage = Vector3.Distance(playerTransform.position, closestPage.position);

            if (distanceToPage > hideDistance)
            {
                SetArrowVisibility(true);
                RotateArrowTowards(closestPage.position); 
            }
            else
            {
                SetArrowVisibility(false);
            }
        } 
        else
        {
            SetArrowVisibility(false);
        }
    } 

    public void ScanMapForPages() 
    { 
        activePages.Clear(); 
        Pages[] foundPages = Object.FindObjectsByType<Pages>(FindObjectsSortMode.None); 
         
        if (foundPages.Length > 0) 
        { 
            activePages.AddRange(foundPages); 
        } 
    } 

    private Transform GetClosestPage() 
    { 
        Transform closest = null; 
        float minDistance = float.MaxValue; 
        Vector3 playerPos = playerTransform.position; 

        for (int i = activePages.Count - 1; i >= 0; i--) 
        { 
            if (activePages[i] == null) 
            { 
                activePages.RemoveAt(i); 
                continue; 
            } 

            if (!activePages[i].gameObject.activeInHierarchy) 
                continue; 

            float distance = Vector3.Distance(playerPos, activePages[i].transform.position); 
            if (distance < minDistance) 
            { 
                minDistance = distance; 
                closest = activePages[i].transform; 
            } 
        } 

        return closest; 
    } 

    private void RotateArrowTowards(Vector3 targetPosition) 
    { 
        Vector3 directionToPage = targetPosition - transform.position; 
        Quaternion targetRotation = Quaternion.LookRotation(directionToPage, Vector3.up); 
        transform.rotation = targetRotation; 
    } 

    private void SetArrowVisibility(bool isVisible)
    {
        if (arrowVisual != null && arrowVisual.activeSelf != isVisible)
        {
            arrowVisual.SetActive(isVisible);
        }
    }
}