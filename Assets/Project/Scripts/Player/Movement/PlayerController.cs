using UnityEngine;

public enum PlayerMovementState
{
    Free,
    Stunned
}

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotationSpeed = 720f;
    public Camera followCamera;

    private CharacterController controller;
    private Vector3 moveDirection;
    public PlayerMovementState movementState = PlayerMovementState.Free;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (followCamera == null)
            followCamera = Camera.main;
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsPaused)
            return;

        if (InputManager.Instance != null && GameManager.Instance != null && InputManager.Instance.IsPausePressedThisFrame())
        {
            bool nextPaused = !GameManager.Instance.IsPaused;
            GameManager.Instance.SetPaused(nextPaused);
            return;
        }

        if (movementState == PlayerMovementState.Stunned)
        {
            controller.Move(Vector3.zero);
            return;
        }

        if (followCamera == null)
            followCamera = Camera.main;

        UpdateMovement();
    }

    private void UpdateMovement()
    {
        Vector2 rawInput = InputManager.Instance != null ? InputManager.Instance.GetMoveInput() : Vector2.zero;
        Vector3 input = new Vector3(rawInput.x, 0f, rawInput.y).normalized;

        Vector3 cameraForward = Vector3.forward;
        Vector3 cameraRight = Vector3.right;
        if (followCamera != null)
        {
            cameraForward = followCamera.transform.forward;
            cameraRight = followCamera.transform.right;
            cameraForward.y = 0f;
            cameraRight.y = 0f;
            cameraForward.Normalize();
            cameraRight.Normalize();
        }

        if (input.sqrMagnitude > 0f)
        {
            float horizontal = rawInput.x;
            float vertical = rawInput.y;
            Vector3 worldMove = cameraForward * vertical + cameraRight * horizontal;
            worldMove.Normalize();
            Quaternion targetRotation = Quaternion.LookRotation(worldMove, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            moveDirection = worldMove;
        }
        else
        {
            moveDirection = Vector3.zero;
        }

        controller.Move(moveDirection * moveSpeed * Time.deltaTime);
    }

    public void SetStunned(bool stunned)
    {
        movementState = stunned ? PlayerMovementState.Stunned : PlayerMovementState.Free;
    }
}
