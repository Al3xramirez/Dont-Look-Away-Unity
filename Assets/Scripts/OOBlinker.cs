using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(TMP_Text))]
public class OOBlinker : MonoBehaviour
{
    private TMP_Text textComponent;
    private List<int> ooIndices = new List<int>();

    [Header("Flicker Timing")]
    [Tooltip("Minimum time (in seconds) before the eyes flicker again.")]
    public float minDelayBetweenFlickers = 2f;
    [Tooltip("Maximum time (in seconds) before the eyes flicker again.")]
    public float maxDelayBetweenFlickers = 5f;

    [Header("Flicker Settings")]
    [Tooltip("Minimum number of rapid flashes per flicker event.")]
    public int minFlashes = 2;
    [Tooltip("Maximum number of rapid flashes per flicker event.")]
    public int maxFlashes = 5;
    [Tooltip("The opacity of the text when it flickers 'off' (0 is invisible, 255 is fully visible).")]
    public byte flickerAlpha = 50; 

    void Start()
    {
        textComponent = GetComponent<TMP_Text>();
        FindOOIndices();
        
        if (ooIndices.Count > 0)
        {
            StartCoroutine(FlickerRoutine());
        }
        else
        {
            Debug.LogWarning("No 'oo' found in the text. Flickerer script will do nothing.");
        }
    }

    void FindOOIndices()
    {
        // Force an initial update so textInfo is fully populated
        textComponent.ForceMeshUpdate(); 
        string text = textComponent.text.ToLower();
        
        for (int i = 0; i < text.Length - 1; i++)
        {
            if (text[i] == 'o' && text[i + 1] == 'o')
            {
                ooIndices.Add(i);
                ooIndices.Add(i + 1);
                i++; // Skip the second 'o' so we don't overlap
            }
        }
    }

    IEnumerator FlickerRoutine()
    {
        while (true)
        {
            // Wait for a random amount of time before the next flicker event
            float delay = Random.Range(minDelayBetweenFlickers, maxDelayBetweenFlickers);
            yield return new WaitForSeconds(delay);

            // Determine how many rapid flashes will happen in this event
            int flashes = Random.Range(minFlashes, maxFlashes);

            for (int i = 0; i < flashes; i++)
            {
                // Turn "off" (drop the alpha)
                SetOOAlpha(flickerAlpha);
                yield return new WaitForSeconds(Random.Range(0.02f, 0.08f)); // Rapid random wait
                
                // Turn "on" (restore alpha to 255)
                SetOOAlpha(255);
                yield return new WaitForSeconds(Random.Range(0.02f, 0.1f)); // Rapid random wait
            }
        }
    }

    void SetOOAlpha(byte alpha)
    {
        TMP_TextInfo textInfo = textComponent.textInfo;

        foreach (int index in ooIndices)
        {
            // Safety check
            if (index >= textInfo.characterCount || !textInfo.characterInfo[index].isVisible)
                continue;

            int materialIndex = textInfo.characterInfo[index].materialReferenceIndex;
            int vertexIndex = textInfo.characterInfo[index].vertexIndex;

            // Get the vertex colors for the specific character
            Color32[] vertexColors = textInfo.meshInfo[materialIndex].colors32;

            // Apply the new alpha to all 4 vertices of the character quad
            for (int j = 0; j < 4; j++)
            {
                vertexColors[vertexIndex + j].a = alpha;
            }
        }

        // Push ONLY the color updates to the mesh (much better for performance than updating geometry)
        textComponent.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
    }
}