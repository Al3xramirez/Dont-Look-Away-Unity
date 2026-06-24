using UnityEngine;
using UnityEngine.AI;

public class StalkerMonster : MonoBehaviour
{
    [Header("Detection Settings")]
    public float detectionRange = 15f;    // Distance to start following
    [Range(-1f, 1f)]
    public float lookThreshold = 0.5f;   // Lower = must look further away; Higher = more sensitive

    [Header("Behavior Settings")]
    public bool followIndefinitely = false; // If true, monster never stops once it starts

    [Header("Attack Settings")]
    public float attackDistance = 2f; // Distance at which the monster can attack
    public float damageCooldown = 5f; // Time between attacks

    private Transform playerCamera;
    private bool hasDetectedPlayer = false;
    private NavMeshAgent agent;
    private Animator animator;

    private bool canDamagePlayer = true;
    private float damageCooldownTimer = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.speed = MainMenuManager.MonsterStartSpeedForSession;
        }
        animator = GetComponent<Animator>();

        if(Camera.main != null)
        {
            playerCamera = Camera.main.transform;
        }
    }

    void Update()
    {
        if (playerCamera == null) return;

        HandleDamageCoolDown();

        float distanceToPlayer = Vector3.Distance(transform.position, playerCamera.position);

        if(distanceToPlayer <= attackDistance && canDamagePlayer)
        {
            AttackPlayer();
            return;
        }

        // Logic for starting/stopping the chase
        if (distanceToPlayer <= detectionRange)
        {
            hasDetectedPlayer = true;
        }
        else if (!followIndefinitely)
        {
            hasDetectedPlayer = false;
        }

        if (hasDetectedPlayer && !IsPlayerLookingAtMe() && canDamagePlayer)
        {
            agent.isStopped = false;
            agent.SetDestination(playerCamera.position);

            if (animator != null)
            {
                animator.speed = 1f;
            }

        }
        else
        {
            agent.isStopped = true;

            if (animator != null)
            {
                animator.speed = 0f;
            }
        }
    }

    bool IsPlayerLookingAtMe()
    {
        // Get direction from camera to monster
        Vector3 dirToMonster = (transform.position - playerCamera.position).normalized;
        
        // Dot product: 1 = looking directly at, -1 = looking exactly away
        float dot = Vector3.Dot(playerCamera.forward, dirToMonster);

        // If dot is high, player is looking towards the monster
        return dot > lookThreshold;
    }

    void AttackPlayer()
    {
        // Start cooldown
        canDamagePlayer = false;
        damageCooldownTimer = damageCooldown;
        agent.isStopped = true;

        GameManager.Instance.TakeDamage(); 
        Debug.Log("Monster has touched player.");

        NaturalCameraMovement cameraMovement = playerCamera.GetComponent<NaturalCameraMovement>();

        if (cameraMovement != null && GameManager.Instance.getGameState()!=GameState.Lost)
        {
            cameraMovement.PlayHitReaction(transform.position);
        }
    }

    void HandleDamageCoolDown()
    {
        if (canDamagePlayer) return;

        if(damageCooldownTimer <= 0f && GameManager.Instance.getGameState()!=GameState.Lost)
        {
            canDamagePlayer = true;
            Debug.Log("Monster can damage player again.");
        }
        else
        {
            damageCooldownTimer -= Time.deltaTime;
        }
    }
}
