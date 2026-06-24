using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider))]
public class LadderClimb : MonoBehaviour
{
    [Header("Player Detection")]
    [SerializeField] private string playerTag = "MainCamera";

    [Header("Climb Settings")]
    [SerializeField] private float climbSpeed = 3f;
    [SerializeField] private bool snapPlayerToLadder = true;
    [SerializeField] private float snapStrength = 4f;

    [Header("Dismount Settings")]
    [SerializeField] private Key dismountKey = Key.Space;
    [SerializeField] private float dismountPushDistance = 1.2f;

    private CharacterController characterController;
    private NaturalCameraMovement playerMovement;
    private bool playerOnLadder;

    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void OnValidate()
    {
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    private void Update()
    {
        if (!playerOnLadder || characterController == null)
        {
            return;
        }

        if (Keyboard.current[dismountKey].wasPressedThisFrame)
        {
            DismountLadder();
            return;
        }

        float climbInput = 0f;

        if (Keyboard.current[Key.W].isPressed)
        {
            climbInput = 1f;
        }
        else if (Keyboard.current[Key.S].isPressed)
        {
            climbInput = -1f;
        }

        Vector3 climbMove = Vector3.up * climbInput * climbSpeed * Time.deltaTime;
        Vector3 snapMove = Vector3.zero;

        if (snapPlayerToLadder)
        {
            Vector3 playerFlatPosition = new Vector3(
                characterController.transform.position.x,
                0f,
                characterController.transform.position.z
            );

            Vector3 ladderFlatPosition = new Vector3(
                transform.position.x,
                0f,
                transform.position.z
            );

            Vector3 snapDirection = ladderFlatPosition - playerFlatPosition;
            snapMove = snapDirection * snapStrength * Time.deltaTime;
        }

        characterController.Move(climbMove + snapMove);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag))
        {
            return;
        }

        characterController = other.GetComponentInParent<CharacterController>();
        playerMovement = other.GetComponentInParent<NaturalCameraMovement>();

        if (characterController != null)
        {
            playerOnLadder = true;

            if (playerMovement != null)
            {
                playerMovement.enabled = false;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(playerTag))
        {
            return;
        }

        ExitLadder();
    }

    private void DismountLadder()
    {
        if (characterController != null)
        {
            // Push the player away from the ladder so they leave the trigger zone.
            Vector3 pushDirection = (characterController.transform.position - transform.position);
            pushDirection.y = 0f;

            if (pushDirection.sqrMagnitude < 0.01f)
            {
                pushDirection = -transform.forward;
            }

            pushDirection.Normalize();

            characterController.Move(pushDirection * dismountPushDistance);
        }

        ExitLadder();
    }

    private void ExitLadder()
    {
        playerOnLadder = false;

        if (playerMovement != null)
        {
            playerMovement.enabled = true;
        }

        characterController = null;
        playerMovement = null;
    }
}