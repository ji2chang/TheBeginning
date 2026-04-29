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
    public Camera followCamera;

    private CharacterController controller;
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
            // Stunned 时仍然需要调用 SimpleMove 来维持重力？传 Vector3.zero 即可
            controller.SimpleMove(Vector3.zero);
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

        // 获取摄像机朝向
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

        Vector3 moveDirection = Vector3.zero;
        if (input.sqrMagnitude > 0f)
        {
            float horizontal = rawInput.x;
            float vertical = rawInput.y;
            moveDirection = cameraForward * vertical + cameraRight * horizontal;
            moveDirection.Normalize();
        }

        // SimpleMove 会自动应用重力，只需传入水平移动方向（Y 轴会被忽略）[citation:1]
        // 速度单位是 米/秒
        controller.SimpleMove(moveDirection * moveSpeed);
    }

    public void SetStunned(bool stunned)
    {
        movementState = stunned ? PlayerMovementState.Stunned : PlayerMovementState.Free;
    }
}