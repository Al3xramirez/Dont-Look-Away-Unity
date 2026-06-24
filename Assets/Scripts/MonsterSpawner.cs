using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;

public class MonsterSpawner : MonoBehaviour
{
    [Header("Monster Settings")]
    public GameObject monsterPrefab;
    public int maxMonsters = 5;

    [Range(0f, 1f)]
    public float spawnProbability = 0.1f; // Chance per tile
    public float minSpacing = 2.0f;       // Minimum distance between monsters

    [Header("Toy Monster Settings")]
    public GameObject toyMonsterPrefab;
    public float specialMonsterSpawnDistance = 5f; // Distance from player to spawn toy monster

    [Header("Book Monster Settings")]
    public GameObject bookMonsterPrefab;
    public float bookMonsterSpawnDistance = 10f; // Distance from player to spawn book monster

    private GridGenerator gridGen;
    private List<Vector3> spawnedPositions = new List<Vector3>();

    // Keeps track of all spawned monsters so other scripts can access them without using FindObjectsByType
    private List<StalkerMonster> spawnedMonsters = new List<StalkerMonster>();
    public List<StalkerMonster> SpawnedMonsters => spawnedMonsters;

    void Start()
    {

    }

    // This method can be called by the GameManager after the grid is generated and NavMesh baked
    // This method can be called by the GameManager after the grid is generated and NavMesh baked
    public void SpawnMonsters()
    {
        spawnedPositions.Clear();
        spawnedMonsters.Clear();

        maxMonsters = MainMenuManager.MaxMonstersForSession;

        if (gridGen == null)
        {
            gridGen = GetComponent<GridGenerator>();
        }

        if (gridGen == null)
        {
            Debug.LogError("MonsterSpawner could not find GridGenerator.");
            return;
        }

        if (monsterPrefab == null)
        {
            Debug.LogWarning("Monster prefab is not assigned.");
            return;
        }

        int currentMonsterCount = 0;
        int attempts = 0;
        int maxAttempts = gridGen.columns * gridGen.rows * 5;

        while (currentMonsterCount < maxMonsters && attempts < maxAttempts)
        {
            attempts++;

            int x = Random.Range(0, gridGen.columns);
            int z = Random.Range(0, gridGen.rows);

            // 1. Check probability
            if (Random.value > spawnProbability)
            {
                continue;
            }

            Vector3 potentialPos = new Vector3(x * gridGen.tileSize, 0, z * gridGen.tileSize);

            if (NavMesh.SamplePosition(potentialPos, out NavMeshHit hit, 10f, NavMesh.AllAreas))
            {
                // 2. Check spacing using the final NavMesh position
                if (!IsSpaceValid(hit.position))
                {
                    continue;
                }

                GameObject monsterObject = Instantiate(monsterPrefab, hit.position, Quaternion.identity, transform);

                AddMonsterToList(monsterObject);

                spawnedPositions.Add(hit.position);
                currentMonsterCount++;
            }
        }

        if (currentMonsterCount < maxMonsters)
        {
            Debug.LogWarning($"Only spawned {currentMonsterCount}/{maxMonsters} monsters. Try lowering Min Spacing or increasing Spawn Probability.");
        }
    }

    bool IsSpaceValid(Vector3 pos)
    {
        foreach (Vector3 existingPos in spawnedPositions)
        {
            if (Vector3.Distance(pos, existingPos) < minSpacing)
            {
                return false;
            }
        }
        return true;
    }

    // Spawns toy monster near the player, called by PageEventManager when X page is collected
    public void SpawnSpecialMonsterNearPlayer()
    {
        if (toyMonsterPrefab == null)
        {
            Debug.LogWarning("Toy monster prefab is not assigned.");
            return;
        }

        if (Camera.main == null)
        {
            Debug.LogWarning("Main Camera not found.");
            return;
        }

        Transform player = Camera.main.transform;

        Vector3 randomDirection = Random.insideUnitSphere;
        randomDirection.y = 0f;
        randomDirection.Normalize();

        Vector3 targetPosition = player.position + randomDirection * specialMonsterSpawnDistance;

        if (NavMesh.SamplePosition(targetPosition, out NavMeshHit hit, 15f, NavMesh.AllAreas))
        {
            GameObject monsterObject = Instantiate(toyMonsterPrefab, hit.position, Quaternion.identity, transform);

            AddMonsterToList(monsterObject);
            Debug.Log("Special monster spawned.");
        }
        else
        {
            Debug.LogWarning("Could not find valid NavMesh position for special monster.");
        }
    }

    public void SpawnBookMonsterNearPlayer()
    {
        if (bookMonsterPrefab == null)
        {
            Debug.LogWarning("Book monster prefab is not assigned.");
            return;
        }

        if (Camera.main == null)
        {
            Debug.LogWarning("Main Camera not found.");
            return;
        }

        Transform player = Camera.main.transform;

        Vector3 randomDirection = Random.insideUnitSphere;
        randomDirection.y = 0f;
        randomDirection.Normalize();

        Vector3 targetPosition = player.position + randomDirection * bookMonsterSpawnDistance;

        if (NavMesh.SamplePosition(targetPosition, out NavMeshHit hit, 15f, NavMesh.AllAreas))
        {
            GameObject monsterObject = Instantiate(bookMonsterPrefab, hit.position, Quaternion.identity, transform);

            AddMonsterToList(monsterObject);

            Debug.Log("Book monster spawned.");
        }
        else
        {
            Debug.LogWarning("Could not find valid NavMesh position for book monster.");
        }
    }

    private void AddMonsterToList(GameObject monsterObject)
    {
        if (monsterObject == null) return;

        StalkerMonster monster = monsterObject.GetComponent<StalkerMonster>();

        if (monster != null)
        {
            spawnedMonsters.Add(monster);
        }
    }
}