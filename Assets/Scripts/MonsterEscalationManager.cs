using UnityEngine;
using UnityEngine.AI;
/* MonsterEscalationManager is responsible for managing the escalation of monster behavior on a specific page
 * This includes increasing monster speeds and implementing the mechanic where if the player looks at a monster for too long, 
 * it will teleport to a new location near the player.
 */
public class MonsterEscalationManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MonsterSpawner monsterSpawner;
    [SerializeField] private Transform playerCamera;

    [Header("Escalation Settings")]
    [SerializeField] private float escalatedMonsterSpeed = 5.5f;
    [SerializeField] private float lookTooLongTime = 2f;
    [SerializeField] private float lookThreshold = 0.5f;
    [SerializeField] private float maxLookDistance = 30f;

    [Header("Teleport Settings")]
    [SerializeField] private float teleportMinDistance = 8f;
    [SerializeField] private float teleportMaxDistance = 16f;
    [SerializeField] private float navMeshSearchRadius = 10f;

    private bool escalationActive = false;
    private StalkerMonster watchedMonster;
    private float lookTimer = 0f;

    // initializes references to the player camera if not set in the inspector
    private void Start()
    {
        if (playerCamera == null && Camera.main != null)
        {
            playerCamera = Camera.main.transform;
        }

        escalatedMonsterSpeed = MainMenuManager.MonsterEscalationSpeedForSession;
        lookTooLongTime = MainMenuManager.MonsterLookTooLongTimeForSession;
    }

    // checks each frame if the player is looking at a monster and handles the escalation mechanic accordingly
    private void Update()
    {
        if (!escalationActive) return;
        if (monsterSpawner == null || playerCamera == null) return;

        StalkerMonster monsterBeingLookedAt = GetMonsterPlayerIsLookingAt();

        if (monsterBeingLookedAt == null)
        {
            watchedMonster = null;
            lookTimer = 0f;
            return;
        }

        if (watchedMonster != monsterBeingLookedAt)
        {
            watchedMonster = monsterBeingLookedAt;
            lookTimer = 0f;
        }

        lookTimer += Time.deltaTime;

        if (lookTimer >= lookTooLongTime)
        {
            lookTimer = 0f;

           if (PageEventManager.Instance != null)
            {
                PageEventManager.Instance.PlayEscalationWhiteFlash();
            } 

            TeleportMonsterNearPlayer(watchedMonster);
        }
    }

    // called by PageEventManager when the player reaches the specific page to start the escalation mechanic
    public void StartPageEscalation()
    {
        escalationActive = true;
        IncreaseMonsterSpeeds();

        Debug.Log("monster escalation started.");
    }

    // iterates through all spawned monsters and increases their NavMeshAgent speed to make them more aggressive
    private void IncreaseMonsterSpeeds()
    {
        foreach (StalkerMonster monster in monsterSpawner.SpawnedMonsters)
        {
            if (monster == null) continue;

            NavMeshAgent agent = monster.GetComponent<NavMeshAgent>();

            if (agent != null)
            {
                agent.speed = escalatedMonsterSpeed;
            }
        }
    }

    // checks which monster the player is currently looking at by calculating the dot product between the camera's forward direction and the direction to each monster
    private StalkerMonster GetMonsterPlayerIsLookingAt()
    {
        StalkerMonster bestMonster = null;
        float bestDot = lookThreshold;

        foreach (StalkerMonster monster in monsterSpawner.SpawnedMonsters)
        {
            if (monster == null) continue;

            Vector3 directionToMonster = monster.transform.position - playerCamera.position;
            directionToMonster.y = 0f;

            float distance = directionToMonster.magnitude;

            if (distance > maxLookDistance) continue;

            directionToMonster.Normalize();

            Vector3 cameraForward = playerCamera.forward;
            cameraForward.y = 0f;
            cameraForward.Normalize();

            float dot = Vector3.Dot(cameraForward, directionToMonster);

            if (dot > bestDot)
            {
                bestDot = dot;
                bestMonster = monster;
            }
        }

        return bestMonster;
    }

    // teleports the specified monster to a new location near the player by
    // finding a random point on the NavMesh within a certain radius and warping the monster there
    private void TeleportMonsterNearPlayer(StalkerMonster monster)
    {
        if (monster == null) return;

        NavMeshAgent agent = monster.GetComponent<NavMeshAgent>();

        if (agent == null) return;

        Vector3 randomDirection = Random.insideUnitSphere;
        randomDirection.y = 0f;
        randomDirection.Normalize();

        float randomDistance = Random.Range(teleportMinDistance, teleportMaxDistance);

        Vector3 targetPosition = playerCamera.position + randomDirection * randomDistance;

        if (NavMesh.SamplePosition(targetPosition, out NavMeshHit hit, navMeshSearchRadius, NavMesh.AllAreas))
        {
            agent.Warp(hit.position);
            agent.ResetPath();

            Vector3 lookDirection = playerCamera.position - monster.transform.position;
            lookDirection.y = 0f;

            if (lookDirection != Vector3.zero)
            {
                monster.transform.rotation = Quaternion.LookRotation(lookDirection);
            }

            Debug.Log("Monster teleported after player stared too long.");
        }
        else
        {
            Debug.LogWarning("Could not find NavMesh position for monster teleport.");
        }
    }

   
}