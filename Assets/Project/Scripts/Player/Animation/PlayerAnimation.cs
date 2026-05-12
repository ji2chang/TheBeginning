using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnimation : MonoBehaviour
{
    // 动画状态枚举（扩展跑步状态）
    public enum AnimState
    {
        Idle,
        WalkUp,
        WalkDown,
        WalkLeft,
        WalkRight,
        RunUp,
        RunDown,
        RunLeft,
        RunRight
    }

    [Header("Components")]
    [SerializeField] private Animator animator;
    [SerializeField] private PlayerController playerController; // 引用 PlayerController

    [Header("Settings")]
    [SerializeField] private float directionUpdateThreshold = 0.1f;

    // 当前动画状态
    private AnimState currentState = AnimState.Idle;

    // 动画名称映射
    private static readonly System.Collections.Generic.Dictionary<AnimState, string> AnimNameMap =
        new System.Collections.Generic.Dictionary<AnimState, string>()
    {
        { AnimState.Idle,      "Idle"       },
        { AnimState.WalkUp,    "WalkUp"     },
        { AnimState.WalkDown,  "WalkDown"   },
        { AnimState.WalkLeft,  "WalkLeft"   },
        { AnimState.WalkRight, "WalkRight"  },
        { AnimState.RunUp,     "RunUp"     },
        { AnimState.RunDown,   "RunDown"   },
        { AnimState.RunLeft,   "RunLeft"   },
        { AnimState.RunRight,  "RunRight"  }
    };

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        // 自动查找同 GameObject 上的 PlayerController（Inspector 未指定时）
        if (playerController == null)
            playerController = GetComponent<PlayerController>();
    }

    private void Start()
    {
        SwitchToState(AnimState.Idle);
    }

    private void Update()
    {
        if (playerController == null) return;

        // 从 PlayerController 读取当前帧状态
        Vector2 moveInput  = playerController.MoveInput;
        bool    isRunning  = playerController.IsRunning;
        bool    isStunned  = playerController.MovementState == PlayerMovementState.Stunned;

        // 受击/眩晕：保持当前方向的 Idle（或你有眩晕动画就在这里处理）
        if (isStunned)
        {
            SwitchToState(AnimState.Idle);
            return;
        }

        // 静止
        if (moveInput.magnitude < directionUpdateThreshold)
        {
            SwitchToState(AnimState.Idle);
            return;
        }

        // 根据主要方向 + 是否跑步 决定状态
        AnimState targetState = GetAnimState(moveInput, isRunning);
        SwitchToState(targetState);
    }

    // 根据输入方向和跑步标志返回对应动画状态
    private AnimState GetAnimState(Vector2 input, bool running)
    {
        bool vertical = Mathf.Abs(input.y) >= Mathf.Abs(input.x);

        if (vertical)
        {
            if (input.y > 0) return running ? AnimState.RunUp   : AnimState.WalkUp;
            else             return running ? AnimState.RunDown  : AnimState.WalkDown;
        }
        else
        {
            if (input.x > 0) return running ? AnimState.RunRight : AnimState.WalkRight;
            else             return running ? AnimState.RunLeft  : AnimState.WalkLeft;
        }
    }

    // 切换动画（相同状态不重播）
    public void SwitchToState(AnimState newState)
    {
        if (currentState == newState) return;

        currentState = newState;

        if (AnimNameMap.TryGetValue(newState, out string animName))
            animator.Play(animName, 0, 0f);
        else
            Debug.LogWarning($"[PlayerAnimation] 未找到动画映射: {newState}");
    }

    public AnimState GetCurrentState() => currentState;
    public bool IsMoving() => currentState != AnimState.Idle;

#if UNITY_EDITOR
    private void OnGUI()
    {
        if (playerController == null) return;
        GUILayout.Label($"Move Input : {playerController.MoveInput}");
        GUILayout.Label($"Is Running : {playerController.IsRunning}");
        GUILayout.Label($"Anim State : {currentState}");
    }
#endif
}