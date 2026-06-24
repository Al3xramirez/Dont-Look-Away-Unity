using System.Collections;
using UnityEngine;

/* SignPointer is a component that can be attached to a sign in the game world. 
 * It will search for the closest page within a specified radius and rotate the sign to point towards it.
 * This helps guide players towards the pages they need to collect.
 */

public class SignPointer : MonoBehaviour
{
    [Header("Sign Settings")]
    [SerializeField] private Transform signToRotate;
    [SerializeField] private float rotationOffsetY = 0f;

    [Header("Search Settings")]
    [SerializeField] private string pageTag = "Page";
    [SerializeField] private float maxWaitTime = 5f;

    [Header("Glow Settings")]
    [SerializeField] private Renderer[] signRenderers;
    [SerializeField] private Color glowingColor = new Color(1f, 0.85f, 0.25f);
    [SerializeField] private float glowingIntensity = 2f;
    [SerializeField] private Color dullColor = Color.black;
    [SerializeField] private float dullIntensity = 0f;

    [Header("Optional Light")]
    [SerializeField] private Light signGlowLight;

    private Transform targetPage;
    private bool isPointingToPage = false;

    // This is called when the script loads
    private void Start()
    {
        if (signRenderers == null || signRenderers.Length == 0)
        {
            signRenderers = GetComponentsInChildren<Renderer>();
        }

        SetGlow(false);
        StartCoroutine(WaitForPagesThenPoint());
    }

    private void Update()
    {
        if (!isPointingToPage) return;

        // If the page was collected, it should become inactive.
        // Once that happens, make the sign dull.
        if (targetPage == null || !targetPage.gameObject.activeInHierarchy)
        {
            isPointingToPage = false;
            SetGlow(false);
        }
    }

    // used to wait for the pages to be generated
    private IEnumerator WaitForPagesThenPoint()
    {
        float timer = 0f;

        while (timer < maxWaitTime)
        {
            GameObject[] pages = GameObject.FindGameObjectsWithTag(pageTag);

            if (pages.Length > 0)
            {
                FindClosestPage(pages);
                yield break;
            }

            timer += Time.deltaTime;
            yield return null;
        }

        Debug.LogWarning($"{gameObject.name}: No pages were found after waiting.");
    }

    // Finds the closest page within the search radius and points the sign towards it
    private void FindClosestPage(GameObject[] pages)
    {
        Transform closestPage = null;
        float closestDistance = Mathf.Infinity;

        foreach (GameObject page in pages)
        {
            float distance = Vector3.Distance(transform.position, page.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestPage = page.transform;
            }
        }

        if (closestPage != null)
        {
            targetPage = closestPage;
            isPointingToPage = true;

            PointToPage(closestPage);
            SetGlow(true);
        }
        else
        {
            Debug.LogWarning($"{gameObject.name}: No pages found within the search radius.");
            SetGlow(false);
        }
    }

    // Rotates the sign to point towards the specified page
    private void PointToPage(Transform page)
    {
        if (signToRotate == null)
        {
            signToRotate = transform;
        }

        Vector3 direction = page.position - signToRotate.position;
        direction.y = 0f;

        if (direction == Vector3.zero) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        signToRotate.rotation = targetRotation * Quaternion.Euler(0f, rotationOffsetY, 0f);
    }

    // Turns the sign glow on or off
    private void SetGlow(bool glowOn)
    {
        Color emissionColor = glowOn
            ? glowingColor * glowingIntensity
            : dullColor * dullIntensity;

        if (signRenderers != null)
        {
            foreach (Renderer rend in signRenderers)
            {
                if (rend == null) continue;

                Material mat = rend.material;
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emissionColor);
            }
        }

        if (signGlowLight != null)
        {
            signGlowLight.enabled = glowOn;
        }
    }
}