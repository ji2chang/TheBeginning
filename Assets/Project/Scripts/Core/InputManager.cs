using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }

    private InputActionMap gameplayMap;
    private InputAction moveAction;
    private InputAction pauseAction;
    private InputAction lockToggleAction;
    private InputAction switchTargetAction;
    private InputAction zoomInAction;
    private InputAction zoomOutAction;
    private InputAction spellConfirmAction;
    private Keyboard keyboard;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        keyboard = Keyboard.current;
        BuildActions();
    }

    private void OnEnable()
    {
        gameplayMap?.Enable();
    }

    private void OnDisable()
    {
        gameplayMap?.Disable();
    }

    private void Update()
    {
        if (keyboard == null)
        {
            keyboard = Keyboard.current;
        }
    }

    private void BuildActions()
    {
        gameplayMap = new InputActionMap("Gameplay");

        moveAction = gameplayMap.AddAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");

        pauseAction = gameplayMap.AddAction("Pause", InputActionType.Button, "<Keyboard>/escape");
        lockToggleAction = gameplayMap.AddAction("LockToggle", InputActionType.Button, "<Keyboard>/k");
        switchTargetAction = gameplayMap.AddAction("SwitchTarget", InputActionType.Button, "<Keyboard>/tab");
        zoomInAction = gameplayMap.AddAction("ZoomIn", InputActionType.Button);
        zoomInAction.AddBinding("<Keyboard>/equal");
        zoomInAction.AddBinding("<Keyboard>/numpadPlus");
        zoomOutAction = gameplayMap.AddAction("ZoomOut", InputActionType.Button);
        zoomOutAction.AddBinding("<Keyboard>/minus");
        zoomOutAction.AddBinding("<Keyboard>/numpadMinus");
        spellConfirmAction = gameplayMap.AddAction("SpellConfirm", InputActionType.Button, "<Keyboard>/space");

        gameplayMap.Enable();
    }

    public Vector2 GetMoveInput()
    {
        return moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
    }

    public float GetOrbitHorizontal()
    {
        Vector2 move = GetMoveInput();
        return move.x;
    }

    public float GetOrbitVertical()
    {
        Vector2 move = GetMoveInput();
        return move.y;
    }

    public bool IsPausePressedThisFrame() => pauseAction != null && pauseAction.WasPressedThisFrame();
    public bool IsLockTogglePressedThisFrame() => lockToggleAction != null && lockToggleAction.WasPressedThisFrame();
    public bool IsSwitchTargetPressedThisFrame() => switchTargetAction != null && switchTargetAction.WasPressedThisFrame();
    public bool IsZoomInPressedThisFrame() => zoomInAction != null && zoomInAction.WasPressedThisFrame();
    public bool IsZoomOutPressedThisFrame() => zoomOutAction != null && zoomOutAction.WasPressedThisFrame();
    public bool IsSpellConfirmPressedThisFrame() => spellConfirmAction != null && spellConfirmAction.WasPressedThisFrame();

    public bool TryGetAnyPressedKeyThisFrame(out KeyCode keyCode)
    {
        keyCode = KeyCode.None;
        if (keyboard == null)
        {
            return false;
        }

        foreach (var key in keyboard.allKeys)
        {
            if (!key.wasPressedThisFrame)
            {
                continue;
            }

            if (System.Enum.TryParse(key.keyCode.ToString(), out KeyCode parsed))
            {
                keyCode = parsed;
                return true;
            }
        }

        return false;
    }
}
