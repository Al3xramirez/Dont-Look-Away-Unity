using UnityEngine;

public class SimpleFogController : MonoBehaviour
{
    [Header("Fog Settings")]
    public bool enableFog = true;
    public Color fogColor = new Color(0.25f, 0.25f, 0.25f);
    public FogMode fogMode = FogMode.ExponentialSquared;

    [Range(0f, 0.2f)]
    public float fogDensity = 0.035f;

    void Start()
    {
        RenderSettings.fog = enableFog;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogMode = fogMode;
        RenderSettings.fogDensity = fogDensity;
    }

    void OnValidate()
    {
        RenderSettings.fog = enableFog;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogMode = fogMode;
        RenderSettings.fogDensity = fogDensity;
    }
}