using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
public class NaturalCameraMovement : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5.0f;
    public float runSpeed = 8.5f;
    public float jumpHeight = 1.5f; // How high you jump in meters
    public float sensitivity = 0.1f;
    public float gravity = -19.62f; // Increased for a snappier feel

    [Header("Run Limit")]
    public float maxRunTime = 2f;
    public float runCooldownTime = 5f;

    [Header("Head Bob")]
    public float bobFreq = 10.0f;
    public float bobHorizAmp = 0.05f;
    public float bobVertAmp = 0.05f;
    [Range(0, 1)] public float smoothing = 0.1f;

    [Header("Hit Reaction")] // This shakes the camera when hit, giving feedback to the player that they took damage
    public float hitReactionDuration = 0.5f;
    public float hitRollAmount = 12f;
    public float hitShakeSpeed = 35f;

    [Header("Footsteps")]
    public float footstepInterval = 0.5f;
    public float runningFootstepInterval = 0.35f;

    [Header("Hit Bump")]
    public float hitBumpDistance = 0.7f;
    public float hitBumpDuration = 0.2f;
    public float hitLookTurnDuration = 0.35f;
    public float hitBumpUpAmount = 0.35f;

    private Coroutine lookAtHitCoroutine;
    private Coroutine bumpCoroutine;
    private float footstepTimer = 0f;

    private CharacterController controller;
    private float vRotation = 0f;
    private float bobTimer = 0f;
    private Vector3 velocity;

    private float currentRunTime;
    private float currentCooldownTime;
    private bool runOnCooldown;

    private float hitReactionTimer = 0f;
    private int hitDirection = 1;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        controller.height = 2.0f;

        currentRunTime = maxRunTime;
        currentCooldownTime = 0f;
        runOnCooldown = false;
    }

    void Update()
    {
        // 1. Rotation (CHANGED TO VIRTUAL INPUT)
        Vector2 mouseDelta = VirtualInput.GetMouseDelta() * sensitivity;
        vRotation -= mouseDelta.y;
        vRotation = Mathf.Clamp(vRotation, -90f, 90f);

        float yRotation = transform.localEulerAngles.y + mouseDelta.x;
        float hitRoll = GetHitRoll();

        transform.localRotation = Quaternion.Euler(vRotation, yRotation, hitRoll);

        // 2. Ground Check & Jump
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        // Jump Logic (CHANGED TO VIRTUAL INPUT)
        if (VirtualInput.IsSpacePressedThisFrame() && controller.isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // 3. Movement (CHANGED TO VIRTUAL INPUT)
        Vector2 input = Vector2.zero;

        if (VirtualInput.IsWPressed())
            input.y = 1;
        else if (VirtualInput.IsSPressed())
            input.y = -1;

        if (VirtualInput.IsAPressed())
            input.x = -1;
        else if (VirtualInput.IsDPressed())
            input.x = 1;

        bool wantsToRun = VirtualInput.IsShiftPressed();
        bool isMoving = input.magnitude > 0.1f;

        // 4. Cooldown Logic
        if (runOnCooldown)
        {
            currentCooldownTime -= Time.deltaTime;

            if (currentCooldownTime <= 0f)
            {
                runOnCooldown = false;
                currentCooldownTime = 0f;
                currentRunTime = maxRunTime;
            }
        }

        bool isRunning = wantsToRun && isMoving && !runOnCooldown && currentRunTime > 0f;

        float speed = isRunning ? runSpeed : walkSpeed;

        if (isRunning)
        {
            currentRunTime -= Time.deltaTime;

            if (currentRunTime <= 0f)
            {
                currentRunTime = 0f;
                runOnCooldown = true;
                currentCooldownTime = runCooldownTime;
            }
        }

        Vector3 move = transform.right * input.x + transform.forward * input.y;
        move.y = 0f;

        controller.Move(move.normalized * speed * Time.deltaTime);

        // 5. Gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // footstep handling
        HandleFootsteps(isMoving, isRunning);

        // 6. Bobbing (Disabled while in the air for realism)
        HandleBob(input.magnitude, isRunning);
    }

    void HandleBob(float magnitude, bool isRunning)
    {
        if (magnitude > 0.1f && controller.isGrounded)
        {
            float speedMult = isRunning ? 1.5f : 1f;
            bobTimer += Time.deltaTime * (bobFreq * speedMult);

            float offsetX = Mathf.Cos(bobTimer / 2) * (bobHorizAmp * speedMult);
            float offsetY = Mathf.Sin(bobTimer) * (bobVertAmp * speedMult);

            controller.center = new Vector3(offsetX, offsetY, 0);
        }
        else
        {
            bobTimer = 0;
            controller.center = Vector3.Lerp(controller.center, Vector3.zero, smoothing);
        }
    }

    // This is called by the enemy when they successfully hit the player,
    // passing in their position so the player can look at them and be bumped away
    public void PlayHitReaction(Vector3 hitSourcePosition)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayPlayerJumpscareSound();
            AudioManager.Instance.PlayPlayerHeavyBreathing();
        }

        if (lookAtHitCoroutine != null)
        {
            StopCoroutine(lookAtHitCoroutine);
        }

        if (bumpCoroutine != null)
        {
            StopCoroutine(bumpCoroutine);
        }

        lookAtHitCoroutine = StartCoroutine(HitReactionSequence(hitSourcePosition));
    }

    // This sequence first turns the player to face the source of the hit,
    // then applies a bump back,
    // and starts the camera shake/roll effect
    private IEnumerator HitReactionSequence(Vector3 hitSourcePosition)
    {
        // First, turn the player toward the monster
        yield return StartCoroutine(SmoothFaceHitSource(hitSourcePosition));

        yield return new WaitForSeconds(0.2f);
        // Then, once the player is facing the monster, bump them away
        bumpCoroutine = StartCoroutine(BumpAwayFromHitSource(hitSourcePosition));

        // Then start the camera roll/shake
        StartHitRoll();
    }

    private void StartHitRoll()
    {
        hitReactionTimer = hitReactionDuration;
        hitDirection *= -1;
    }

    private float GetHitRoll()
    {
        if (hitReactionTimer <= 0f) return 0f;

        hitReactionTimer -= Time.deltaTime;

        float progress = hitReactionTimer / hitReactionDuration;
        float shake = Mathf.Sin(Time.time * hitShakeSpeed) * hitRollAmount * progress;

        return shake * hitDirection;
    }

    // Footstep handling: plays footstep sounds based on movement and running state,
    // with intervals to prevent spamming
    private void HandleFootsteps(bool isMoving, bool isRunning)
    {
        if (!controller.isGrounded || !isMoving)
        {
            return;
        }

        float interval = isRunning ? runningFootstepInterval : footstepInterval;

        footstepTimer -= Time.deltaTime;

        if (footstepTimer <= 0f)
        {

            if (AudioManager.Instance != null)
            {
                {
                    AudioManager.Instance.PlayWalkingFootsteps();
                }

                footstepTimer = interval;
            }
        }
    }

    // This coroutine applies a bump to the player's position, pushing them away from the source of the hit
    private IEnumerator BumpAwayFromHitSource(Vector3 hitSourcePosition)
    {
        Vector3 bumpDirection = transform.position - hitSourcePosition;
        bumpDirection.y = 0f;

        if (bumpDirection.sqrMagnitude < 0.001f)
        {
            yield break;
        }

        bumpDirection.Normalize();

        float timer = 0f;

        while (timer < hitBumpDuration)
        {
            timer += Time.deltaTime;

            float progress = timer / hitBumpDuration;
            float strength = 1f - progress;

            Vector3 horizontalMovement = bumpDirection * hitBumpDistance * strength * Time.deltaTime / hitBumpDuration;
            Vector3 upwardMovement = Vector3.up * hitBumpUpAmount * strength * Time.deltaTime / hitBumpDuration;

            controller.Move(horizontalMovement + upwardMovement);

            yield return null;
        }
    }

    // This coroutine smoothly rotates the player to face the source of the hit,
    // giving feedback on where the attack came from
    private IEnumerator SmoothFaceHitSource(Vector3 hitSourcePosition)
    {
        Vector3 directionToSource = hitSourcePosition - transform.position;
        directionToSource.y = 0f;

        if (directionToSource.sqrMagnitude < 0.001f)
        {
            yield break;
        }

        Quaternion startRotation = transform.localRotation;

        Quaternion targetRotation = Quaternion.Euler(
            vRotation,
            Quaternion.LookRotation(directionToSource.normalized).eulerAngles.y,
            0f
        );

        float timer = 0f;

        while (timer < hitLookTurnDuration)
        {
            timer += Time.deltaTime;

            float t = timer / hitLookTurnDuration;
            transform.localRotation = Quaternion.Slerp(startRotation, targetRotation, t);

            yield return null;
        }

        transform.localRotation = targetRotation;
    }

    public void Cheat(float speed, float jump)
    {
        walkSpeed = speed;
        jumpHeight = jump;
    }

}