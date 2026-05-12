using UnityEngine;

public enum PlayerMovementState
{
    Free,
    Stunned
}

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private CharacterController controller;
    [SerializeField] private Camera followCamera;
    [SerializeField] private Animator animator;
    
    [Header("Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float runSpeedMultiplier = 1.7f; // Shift 跑步时速度倍率（170%）
    
    private PlayerControl controls;
    private Vector2 moveInput ;
    private Vector3 moveDirection;
    private bool isRunning;
    private PlayerMovementState movementState = PlayerMovementState.Free;
    private const int FACING_DOWN = 0;
    private const int FACING_UP = 1;
    private const int FACING_LEFT = 2;
    private const int FACING_RIGHT = 3;
    public Vector2 MoveInput     => moveInput;
    public bool    IsRunning     => isRunning;
    public PlayerMovementState MovementState => movementState;
    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        controls = new PlayerControl();
        if (followCamera == null)
            followCamera = Camera.main;
    }

    private void OnEnable()
    {
        controls.Enable();
    }

    private void OnDisable()
    {
        controls.Disable();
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
            controller.SimpleMove(Vector3.zero);
            return;
        }

        UpdateMovement();
        UpdateAnimation();
    }

    private void UpdateMovement()
    {
        Vector2 rawInput = controls.Player.Move.ReadValue<Vector2>();
        Vector3 input = new Vector3(rawInput.x, 0f, rawInput.y).normalized;

        // 检测 Shift 键（左/右 Shift 均可触发跑步）
        isRunning = controls.Player.Run.IsPressed();
        
        // 更新 moveInput 供 UpdateAnimation() 使用
        moveInput = rawInput;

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
        
        moveDirection = Vector3.zero;
        if (input.sqrMagnitude > 0f)
        {
            float horizontal = rawInput.x;
            float vertical = rawInput.y;
            moveDirection = cameraForward * vertical + cameraRight * horizontal;
            moveDirection.Normalize();
        }

        // 跑步时乘以倍率，否则保持原速
        float currentSpeed = isRunning ? moveSpeed * runSpeedMultiplier : moveSpeed;
        controller.SimpleMove(moveDirection * currentSpeed);
    }

    private void UpdateAnimation()
    {
        if (animator == null) return;
        
        if (Mathf.Abs(moveInput.y) > 0.1f)
        {
            if (moveInput.y > 0)
                animator.SetInteger("facing", FACING_UP);
            else if (moveInput.y < 0)
                animator.SetInteger("facing", FACING_DOWN);
        }
        else if (Mathf.Abs(moveInput.x) > 0.1f)
        {
            if (moveInput.x > 0)
                animator.SetInteger("facing", FACING_RIGHT);
            else if (moveInput.x < 0)
                animator.SetInteger("facing", FACING_LEFT);
        }

        // Speed 传入实际移动速度，Blend Tree 可区分走路/跑步动画
        float currentSpeed = isRunning ? moveSpeed * runSpeedMultiplier : moveSpeed;
        animator.SetFloat("Speed", moveDirection.magnitude * currentSpeed);
    }

    public void SetStunned(bool stunned)
    {
        movementState = stunned ? PlayerMovementState.Stunned : PlayerMovementState.Free;
    }
}