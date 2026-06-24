using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CameraFadeIn : MonoBehaviour
{
    [Header("Fade Settings")]
    [Tooltip("How long to wait before the fade starts (in seconds).")]
    public float delayBeforeFade = 1f;
    [Tooltip("How long the fade takes in seconds.")]
    public float fadeDuration = 2f;
    [Tooltip("The color to fade from.")]
    public Color fadeColor = Color.black;
    
    [Header("UI Settings")]
    [Tooltip("Set this lower than your main UI Canvas sorting order so the UI renders on top of the fade.")]
    public int canvasSortingOrder = -10;

    private Image fadeImage;

    void Start()
    {
        SetupFadeCanvas();
        StartCoroutine(FadeRoutine());
    }

    void SetupFadeCanvas()
    {
        // 1. Create a new Canvas GameObject
        GameObject canvasObject = new GameObject("AutoFadeCanvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        
        // This is the magic number. As long as it is lower than your other Canvases, 
        // the UI will sit on top of the black fade.
        canvas.sortingOrder = canvasSortingOrder; 

        // 2. Create the Image GameObject
        GameObject imageObject = new GameObject("FadeImage");
        imageObject.transform.SetParent(canvasObject.transform, false);
        fadeImage = imageObject.AddComponent<Image>();
        
        // Start fully opaque
        fadeColor.a = 1f;
        fadeImage.color = fadeColor;

        // 3. Stretch the image to perfectly fill the entire screen
        RectTransform rect = fadeImage.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;
    }

    IEnumerator FadeRoutine()
    {
        // Wait for the specified delay before doing anything else
        if (delayBeforeFade > 0f)
        {
            yield return new WaitForSeconds(delayBeforeFade);
        }

        float elapsed = 0f;
        
        // We want to fade the alpha from 1 to 0
        Color startColor = fadeColor;
        Color endColor = new Color(fadeColor.r, fadeColor.g, fadeColor.b, 0f);

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            fadeImage.color = Color.Lerp(startColor, endColor, elapsed / fadeDuration);
            yield return null; // Wait for the next frame
        }

        // Ensure we hit exactly 0 alpha at the end
        fadeImage.color = endColor;

        // Clean up the generated canvas so it isn't sitting in memory invisible
        Destroy(fadeImage.canvas.gameObject);
    }
}