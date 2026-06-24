using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

[System.Serializable]
public class TileType
{
    public GameObject prefab;
    [Range(0, 100)]
    public float weight;
}

[System.Serializable]
public class PrebuiltEnvironment
{
    public GameObject prefab;
    public int widthInTiles = 4;
    public int lengthInTiles = 4;
    
    public bool forceInclude;
    public int maxSpawns = 1;
    [Range(0, 100)]
    public float spawnChance = 50f;
}

// A simple struct to hold our prebuilts in memory until the map is validated
public struct QueuedPrebuilt
{
    public GameObject prefab;
    public Vector3 position;
}

public class GridGenerator : MonoBehaviour
{
    [Header("Tile Categories")]
    public List<TileType> flatTiles;
    public List<TileType> slopeTiles;
    public List<TileType> cornerTiles;
    public List<TileType> inwardCornerTiles;

    [Header("Prebuilt Environments")]
    public List<PrebuiltEnvironment> prebuilts;

    [Header("Grid Settings")]
    public int columns = 20;
    public int rows = 20;
    public float tileSize = 1f;
    public float elevationStep = 1f;

    [Header("Terrain Generation")]
    public int numberOfHills = 5;
    public int numberOfValleys = 3;

    [Header("Optimization Settings")]
    [Tooltip("How many times the script can recalculate the math before giving up.")]
    public int maxMathRetries = 20;

    [Tooltip("Minimum distance required between any two prebuilt environments.")]
    public float minPrebuiltDistance = 10f;

    private bool[,] occupiedTiles;
    private bool[,] lockedVertices;

    void Start()
    {
        
    }

    public void GenerateGrid()
    {
        ClearGrid();

        int[,] vertices = null;
        List<QueuedPrebuilt> queuedPrebuilts = new List<QueuedPrebuilt>();
        bool mapIsValid = false;

        // --- THE MATH PHASE ---
        // This loop happens entirely in memory and takes fractions of a millisecond.
        for (int attempt = 1; attempt <= maxMathRetries; attempt++)
        {
            // Reset arrays for a fresh mathematical pass
            vertices = new int[columns + 1, rows + 1];
            occupiedTiles = new bool[columns, rows];
            lockedVertices = new bool[columns + 1, rows + 1];
            queuedPrebuilts.Clear();

            QueuePrebuilts(vertices, queuedPrebuilts);
            ApplyTerrainFeatures(vertices, numberOfHills, 1);
            ApplyTerrainFeatures(vertices, numberOfValleys, -1);
            SmoothTerrain(vertices);

            // Check for holes AND check the prebuilt distances.
            // 1. Evaluate the conditions
            bool hasHoles = CheckForHoles(vertices);
            bool prebuiltsValid = CheckPrebuiltDistances(queuedPrebuilts);

            // 2. Print to console if either fails
            if (hasHoles) 
            {
                Debug.Log($"Attempt {attempt} failed: Holes detected in terrain.");
            }
            if (!prebuiltsValid) 
            {
                Debug.Log($"Attempt {attempt} failed: Prebuilts are too close together.");
            }

            // 3. Check for success
            if (!hasHoles && prebuiltsValid)
            {
                mapIsValid = true;
                if (attempt > 1) Debug.Log($"Valid map found mathematically on attempt {attempt}. Proceeding to spawn.");
                break;
            }
        }
        
        // Force Unity to clean up all the dead arrays from the failed math loops
        // before we move on to loading a scene or spawning GameObjects.
        System.GC.Collect();

        if (!mapIsValid)
        {
            Debug.LogError($"Failed to generate a perfect map after {maxMathRetries} math iterations. Returning to the first scene.");
            
            // Load the first scene in your Build Settings (Index 0)
            SceneManager.LoadScene(0); 
            
            // Stop this method immediately so it doesn't try to spawn the broken map
            return; 
        }

        // --- THE SPAWN PHASE ---
        // Now that the math is proven perfect (or we hit the retry limit), we actually spawn the GameObjects.
        SpawnQueuedPrebuilts(queuedPrebuilts);
        SpawnTiles(vertices);
    }

    void ClearGrid()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }
    }

    [ContextMenu("Run 100 Generation Tests")]
    public void TestGeneration100Times()
    {
        int totalTests = 100;
        int successCount = 0;
        int failureCount = 0;
        int totalRetriesUsed = 0;

        Debug.Log($"Starting {totalTests} tests. Max math retries set to {maxMathRetries}. Unity might freeze for a moment...");

        for (int test = 1; test <= totalTests; test++)
        {
            bool mapIsValid = false;
            int[,] testVertices = null;
            List<QueuedPrebuilt> testPrebuilts = new List<QueuedPrebuilt>();

            for (int attempt = 1; attempt <= maxMathRetries; attempt++)
            {
                // Reset arrays
                testVertices = new int[columns + 1, rows + 1];
                occupiedTiles = new bool[columns, rows];
                lockedVertices = new bool[columns + 1, rows + 1];
                testPrebuilts.Clear();

                // Run math
                QueuePrebuilts(testVertices, testPrebuilts);
                ApplyTerrainFeatures(testVertices, numberOfHills, 1);
                ApplyTerrainFeatures(testVertices, numberOfValleys, -1);
                SmoothTerrain(testVertices);

                // Validate
                bool hasHoles = CheckForHoles(testVertices);
                bool prebuiltsValid = CheckPrebuiltDistances(testPrebuilts);

                if (!hasHoles && prebuiltsValid)
                {
                    mapIsValid = true;
                    successCount++;
                    totalRetriesUsed += attempt;
                    break; // Move on to the next test
                }
            }

            if (!mapIsValid)
            {
                failureCount++;
            }
        }

        // Clean up the massive amount of garbage we just generated
        System.GC.Collect();

        // Print final report
        if (successCount > 0)
        {
            float avgRetries = (float)totalRetriesUsed / successCount;
            Debug.Log($"<b>TEST COMPLETE:</b> {successCount} Successes | {failureCount} Failures.\nWhen successful, it took an average of {avgRetries:F1} retries to find a valid map.");
        }
        else
        {
            Debug.LogError($"<b>TEST COMPLETE:</b> 0 Successes | {failureCount} Failures.\nYour generation rules are mathematically impossible for this grid size.");
        }
    }

    bool CheckForHoles(int[,] vertices)
    {
        for (int x = 0; x < columns; x++)
        {
            for (int z = 0; z < rows; z++)
            {
                if (occupiedTiles[x, z]) continue;

                int bl = vertices[x, z];         
                int br = vertices[x + 1, z];     
                int tl = vertices[x, z + 1];     
                int tr = vertices[x + 1, z + 1]; 

                int maxH = Mathf.Max(Mathf.Max(bl, br), Mathf.Max(tl, tr));
                int minH = Mathf.Min(Mathf.Min(bl, br), Mathf.Min(tl, tr));

                if (maxH - minH > 1) return true; // Hole found mathematically
            }
        }
        return false; 
    }

    bool CheckPrebuiltDistances(List<QueuedPrebuilt> queue)
    {
        // If there's 1 or 0 prebuilts, they obviously aren't too close to anything.
        if (queue.Count <= 1) return true;

        for (int i = 0; i < queue.Count; i++)
        {
            for (int j = i + 1; j < queue.Count; j++)
            {
                if (Vector3.Distance(queue[i].position, queue[j].position) < minPrebuiltDistance)
                {
                    return false; // Found two prebuilts that are too close
                }
            }
        }
        return true; // All prebuilts passed the distance check
    }

    // Renamed and modified: Instead of instantiating, we queue them in memory.
    void QueuePrebuilts(int[,] vertices, List<QueuedPrebuilt> queue)
    {
        foreach (var prebuilt in prebuilts)
        {
            int spawnAttempts = prebuilt.maxSpawns;

            for (int i = 0; i < spawnAttempts; i++)
            {
                bool isForced = (i == 0 && prebuilt.forceInclude);

                if (!isForced && Random.Range(0f, 100f) > prebuilt.spawnChance) continue; 

                bool placed = false;
                int attempts = 0;

                while (!placed && attempts < 50)
                {
                    attempts++;
                    int startX = Random.Range(0, columns - prebuilt.widthInTiles + 1);
                    int startZ = Random.Range(0, rows - prebuilt.lengthInTiles + 1);

                    if (IsAreaFree(startX, startZ, prebuilt.widthInTiles, prebuilt.lengthInTiles))
                    {
                        for (int x = startX; x < startX + prebuilt.widthInTiles; x++)
                        {
                            for (int z = startZ; z < startZ + prebuilt.lengthInTiles; z++)
                            {
                                occupiedTiles[x, z] = true;
                            }
                        }

                        for (int x = startX; x <= startX + prebuilt.widthInTiles; x++)
                        {
                            for (int z = startZ; z <= startZ + prebuilt.lengthInTiles; z++)
                            {
                                lockedVertices[x, z] = true;
                                vertices[x, z] = 0; 
                            }
                        }

                        // Store in memory instead of spawning
                        Vector3 position = new Vector3(startX * tileSize, 0, startZ * tileSize);
                        queue.Add(new QueuedPrebuilt { prefab = prebuilt.prefab, position = position });
                        
                        placed = true;
                    }
                }

                if (!placed && isForced)
                {
                    Debug.LogWarning($"Could not find space to force include prebuilt: {prebuilt.prefab.name}");
                }
            }
        }
    }

    void SpawnQueuedPrebuilts(List<QueuedPrebuilt> queue)
    {
        foreach (var qp in queue)
        {
            Instantiate(qp.prefab, qp.position, Quaternion.identity, transform);
        }
    }

    bool IsAreaFree(int startX, int startZ, int width, int length)
    {
        for (int x = startX; x < startX + width; x++)
        {
            for (int z = startZ; z < startZ + length; z++)
            {
                if (occupiedTiles[x, z]) return false;
            }
        }
        return true;
    }

    void ApplyTerrainFeatures(int[,] vertices, int count, int heightDelta)
    {
        for (int i = 0; i < count; i++)
        {
            int width = Random.value > 0.5f ? Random.Range(3, 5) : Random.Range(2, 4);
            int height = Random.value > 0.5f ? Random.Range(2, 4) : Random.Range(3, 5);

            int startX = Random.Range(0, Mathf.Max(1, columns - width + 1));
            int startZ = Random.Range(0, Mathf.Max(1, rows - height + 1));

            for (int x = startX; x < startX + width; x++)
            {
                for (int z = startZ; z < startZ + height; z++)
                {
                    if (x >= 0 && x <= columns && z >= 0 && z <= rows)
                    {
                        if (!lockedVertices[x, z])
                        {
                            vertices[x, z] += heightDelta;
                        }
                    }
                }
            }
        }
    }

    void SmoothTerrain(int[,] vertices)
    {
        bool changed = true;
        int maxLoops = 50; 
        int loops = 0;

        while (changed && loops < maxLoops)
        {
            changed = false;
            loops++;
            
            for (int x = 0; x <= columns; x++)
            {
                for (int z = 0; z <= rows; z++)
                {
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        for (int dz = -1; dz <= 1; dz++)
                        {
                            int nx = x + dx, nz = z + dz;
                            if (nx >= 0 && nx <= columns && nz >= 0 && nz <= rows)
                            {
                                int diff = vertices[x, z] - vertices[nx, nz];
                                
                                if (Mathf.Abs(diff) > 1)
                                {
                                    if (lockedVertices[nx, nz] && !lockedVertices[x, z]) 
                                    {
                                        vertices[x, z] += (diff > 0) ? -1 : 1; 
                                        changed = true;
                                    }
                                    else if (lockedVertices[x, z] && !lockedVertices[nx, nz]) 
                                    {
                                        vertices[nx, nz] += (diff > 0) ? 1 : -1;
                                        changed = true;
                                    }
                                    else if (!lockedVertices[x, z] && !lockedVertices[nx, nz])
                                    {
                                        int absX = Mathf.Abs(vertices[x, z]);
                                        int absN = Mathf.Abs(vertices[nx, nz]);

                                        if (absX > absN) { vertices[nx, nz] += (vertices[x, z] > vertices[nx, nz]) ? 1 : -1; changed = true; }
                                        else if (absN > absX) { vertices[x, z] += (vertices[nx, nz] > vertices[x, z]) ? 1 : -1; changed = true; }
                                        else 
                                        {
                                            vertices[x, z] += (vertices[x, z] > 0) ? -1 : 1;
                                            vertices[nx, nz] += (vertices[nx, nz] > 0) ? -1 : 1;
                                            changed = true;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            } 

            for (int x = 0; x < columns; x++)
            {
                for (int z = 0; z < rows; z++)
                {
                    int bl = vertices[x, z], br = vertices[x + 1, z];
                    int tl = vertices[x, z + 1], tr = vertices[x + 1, z + 1];

                    if (bl == tr && br == tl && bl != br)
                    {
                        int maxH = Mathf.Max(bl, br);
                        int minH = Mathf.Min(bl, br);
                        bool raisedAny = false;

                        if (vertices[x, z] < maxH && !lockedVertices[x, z]) { vertices[x, z] = maxH; changed = true; raisedAny = true; }
                        if (vertices[x + 1, z] < maxH && !lockedVertices[x + 1, z]) { vertices[x + 1, z] = maxH; changed = true; raisedAny = true; }
                        if (vertices[x, z + 1] < maxH && !lockedVertices[x, z + 1]) { vertices[x, z + 1] = maxH; changed = true; raisedAny = true; }
                        if (vertices[x + 1, z + 1] < maxH && !lockedVertices[x + 1, z + 1]) { vertices[x + 1, z + 1] = maxH; changed = true; raisedAny = true; }

                        if (!raisedAny)
                        {
                            if (vertices[x, z] == maxH && !lockedVertices[x, z]) { vertices[x, z] = minH; changed = true; }
                            if (vertices[x + 1, z] == maxH && !lockedVertices[x + 1, z]) { vertices[x + 1, z] = minH; changed = true; }
                            if (vertices[x, z + 1] == maxH && !lockedVertices[x, z + 1]) { vertices[x, z + 1] = minH; changed = true; }
                            if (vertices[x + 1, z + 1] == maxH && !lockedVertices[x + 1, z + 1]) { vertices[x + 1, z + 1] = minH; changed = true; }
                        }
                    }
                }
            }
        }
    }

    void SpawnTiles(int[,] vertices)
    {
        for (int x = 0; x < columns; x++)
        {
            for (int z = 0; z < rows; z++)
            {
                if (occupiedTiles[x, z]) continue;

                int bl = vertices[x, z];         
                int br = vertices[x + 1, z];     
                int tl = vertices[x, z + 1];     
                int tr = vertices[x + 1, z + 1]; 

                int minH = Mathf.Min(Mathf.Min(bl, br), Mathf.Min(tl, tr));

                int lbl = (bl > minH) ? 1 : 0;
                int lbr = (br > minH) ? 1 : 0;
                int ltl = (tl > minH) ? 1 : 0;
                int ltr = (tr > minH) ? 1 : 0;

                int config = (lbl << 3) | (lbr << 2) | (ltl << 1) | ltr;

                GameObject prefab = null;
                float rotation = 0f;

                switch (config)
                {
                    case 0: prefab = GetRandomTile(flatTiles); break;
                    case 1: prefab = GetRandomTile(cornerTiles); rotation = 0f; break;
                    case 2: prefab = GetRandomTile(cornerTiles); rotation = 270f; break;
                    case 4: prefab = GetRandomTile(cornerTiles); rotation = 90f; break;
                    case 8: prefab = GetRandomTile(cornerTiles); rotation = 180f; break;
                    case 3: prefab = GetRandomTile(slopeTiles); rotation = 0f; break;
                    case 5: prefab = GetRandomTile(slopeTiles); rotation = 90f; break;
                    case 10: prefab = GetRandomTile(slopeTiles); rotation = 270f; break;
                    case 12: prefab = GetRandomTile(slopeTiles); rotation = 180f; break;
                    case 7: prefab = GetRandomTile(inwardCornerTiles); rotation = 0f; break;
                    case 11: prefab = GetRandomTile(inwardCornerTiles); rotation = 270f; break;
                    case 13: prefab = GetRandomTile(inwardCornerTiles); rotation = 90f; break;
                    case 14: prefab = GetRandomTile(inwardCornerTiles); rotation = 180f; break;
                    case 6: prefab = GetRandomTile(slopeTiles); rotation = 90f; break; 
                    case 9: prefab = GetRandomTile(slopeTiles); rotation = 0f; break; 
                    default: prefab = GetRandomTile(flatTiles); break; 
                }

                if (prefab != null)
                {
                    Vector3 position = new Vector3(x * tileSize, minH * elevationStep, z * tileSize);
                    Instantiate(prefab, position, Quaternion.Euler(0, rotation, 0), transform);
                }
            }
        }
    }

    GameObject GetRandomTile(List<TileType> tileList)
    {
        if (tileList == null || tileList.Count == 0) return null;

        float totalWeight = 0;
        foreach (var tile in tileList) totalWeight += tile.weight;

        float randomValue = Random.Range(0, totalWeight);
        float currentWeight = 0;

        foreach (var tile in tileList)
        {
            currentWeight += tile.weight;
            if (randomValue <= currentWeight) return tile.prefab;
        }
        return tileList[0].prefab;
    }
}