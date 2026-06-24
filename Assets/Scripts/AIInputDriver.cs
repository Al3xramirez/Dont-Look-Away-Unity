using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class MenuAIInputDriver : MonoBehaviour
{
    [Header("Pathfinding")]
    public float wanderRadius = 40f;
    [Tooltip("How close the AI needs to get to a path corner before targeting the next one.")]
    public float cornerWaypointTolerance = 2.5f;
    
    [Header("Cinematic Look Smoothing")]
    [Tooltip("Higher number = slower, smoother turns. 0.4 to 0.8 is great for cinematic AI.")]
    public float lookSmoothTime = 0.5f;
    public float scriptSensitivity = 0.1f;

    private NavMeshAgent agent;
    private float targetYaw;
    private float stuckTimer;
    
    private bool isWalking;
    private bool isTurningInPlace; // Prevents start/stop stuttering on corners

    private NavMeshPath currentPath;
    private int currentCornerIndex;

    // References used by SmoothDamp to track momentum
    private float yawVelocity;
    private float pitchVelocity;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updatePosition = false;
        agent.updateRotation = false;
        currentPath = new NavMeshPath();
    }

    void OnEnable()
    {
        VirtualInput.aiControlled = true;
        agent.Warp(transform.position); 
        PickNewDestination();
    }

    void Update()
    {
        if (!VirtualInput.aiControlled) return;
        
        // FORCE THE CURSOR FREE FOR THE UI MENU
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (Time.time > stuckTimer)
        {
            PickNewDestination();
        }

        if (isWalking && currentPath != null && currentPath.corners.Length > 1)
        {
            FollowPathCorners();
        }

        // Steer the camera and get the remaining angle difference
        float yawDiff = CalculateSmoothMouseDelta();
        
        // HYSTERESIS LOOP (Fixes the walk stutter):
        // If the turn is sharp, stop and plant feet.
        if (Mathf.Abs(yawDiff) > 45f) 
        {
            isTurningInPlace = true;
        }
        // Don't start walking again until we are almost perfectly lined up.
        else if (Mathf.Abs(yawDiff) < 10f) 
        {
            isTurningInPlace = false;
        }

        VirtualInput.wPressed = isWalking && !isTurningInPlace;
        
        // Ensure all other keys are dead
        VirtualInput.sPressed = false;
        VirtualInput.aPressed = false;
        VirtualInput.dPressed = false;
        VirtualInput.shiftPressed = false;
    }

    private void FollowPathCorners()
    {
        if (currentCornerIndex >= currentPath.corners.Length)
        {
            PickNewDestination();
            return;
        }

        Vector3 targetCorner = currentPath.corners[currentCornerIndex];
        
        Vector2 currentPos2D = new Vector2(transform.position.x, transform.position.z);
        Vector2 targetPos2D = new Vector2(targetCorner.x, targetCorner.z);
        float distanceToCorner = Vector2.Distance(currentPos2D, targetPos2D);

        if (distanceToCorner < cornerWaypointTolerance)
        {
            currentCornerIndex++;
            
            if (currentCornerIndex >= currentPath.corners.Length)
            {
                PickNewDestination();
                return;
            }
            targetCorner = currentPath.corners[currentCornerIndex];
        }

        Vector3 directionToTarget = (targetCorner - transform.position).normalized;
        directionToTarget.y = 0; 

        if (directionToTarget.sqrMagnitude > 0.01f)
        {
            targetYaw = Quaternion.LookRotation(directionToTarget).eulerAngles.y;
        }
        
        if (Vector3.Distance(agent.nextPosition, transform.position) > 3f)
        {
            agent.Warp(transform.position);
        }
    }

    private void PickNewDestination()
    {
        agent.Warp(transform.position);

        Vector3 randomDirection = Random.insideUnitSphere * wanderRadius;
        randomDirection += transform.position;
        
        if (NavMesh.SamplePosition(randomDirection, out NavMeshHit hit, wanderRadius, NavMesh.AllAreas))
        {
            agent.CalculatePath(hit.position, currentPath);
            
            if (currentPath.status != NavMeshPathStatus.PathInvalid && currentPath.corners.Length > 1)
            {
                isWalking = true;
                currentCornerIndex = 1; 
                stuckTimer = Time.time + 15f; 
                return; 
            }
        }
        
        isWalking = false;
        stuckTimer = Time.time + 1.5f;
    }

    private float CalculateSmoothMouseDelta()
    {
        // 1. HORIZONTAL (Yaw) with Spring Physics
        float currentYaw = transform.eulerAngles.y;
        
        // SmoothDamp calculates a buttery-smooth transition curve to the target
        float nextYaw = Mathf.SmoothDampAngle(currentYaw, targetYaw, ref yawVelocity, lookSmoothTime);
        
        // Find the exact mathematical difference needed for this specific frame
        float stepX = Mathf.DeltaAngle(currentYaw, nextYaw);
        float simulatedMouseX = stepX / scriptSensitivity;

        // 2. VERTICAL (Pitch) locked to 0 with Spring Physics
        float currentPitch = transform.eulerAngles.x;
        if (currentPitch > 180f) currentPitch -= 360f; 
        
        float nextPitch = Mathf.SmoothDampAngle(currentPitch, 0f, ref pitchVelocity, lookSmoothTime);
        float stepY = Mathf.DeltaAngle(currentPitch, nextPitch);
        float simulatedMouseY = -stepY / scriptSensitivity; 

        // Apply to the virtual hardware layer
        VirtualInput.simulatedMouseDelta = new Vector2(simulatedMouseX, simulatedMouseY);

        // Return the remaining distance to the target so the Walk logic knows if it's safe to step forward
        return Mathf.DeltaAngle(currentYaw, targetYaw); 
    }

    void OnDisable()
    {
        VirtualInput.aiControlled = false;
    }
}