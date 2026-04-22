using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotationSpeed = 720f;
    public Camera followCamera;

    private CharacterController controller;
    private Vector3 moveDirection;
    private Keyboard keyboard;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        keyboard = Keyboard.current;
        if (followCamera == null)
            followCamera = Camera.main;
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsPaused)
            return;

        if (keyboard == null)
            keyboard = Keyboard.current;
        if (followCamera == null)
            followCamera = Camera.main;

        UpdateMovement();
    }

    private void UpdateMovement()
    {
        if (keyboard == null)
            return;

        float horizontal = (keyboard[Key.D].isPressed ? 1f : 0f) + (keyboard[Key.A].isPressed ? -1f : 0f);
        float vertical = (keyboard[Key.W].isPressed ? 1f : 0f) + (keyboard[Key.S].isPressed ? -1f : 0f);
        Vector3 input = new Vector3(horizontal, 0f, vertical).normalized;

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
}
