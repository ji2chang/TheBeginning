using UnityEngine;

public class HD2DCameraController : MonoBehaviour
{
    public Transform player; // Reference to the player transform
    public float followSpeed = 5f;
    public float orthographicSize = 6f;
    public Vector3 offset = new Vector3(0f, 10f, -10f);

    private Camera cameraComponent;
    private Transform currentTarget;
    private bool lockMode;
    private float zoomSize = 6f;

    private void Awake()
    {
        cameraComponent = GetComponent<Camera>();
        cameraComponent.orthographic = true;
        zoomSize = orthographicSize;
        cameraComponent.orthographicSize = zoomSize;
        
        // Auto-find player reference if not assigned
        if (player == null)
            player = FindFirstObjectByType<PlayerController>()?.transform;

        currentTarget = player; // Default to player

        // Subscribe to target change events
        EventBus.Subscribe(GameEvents.TargetChanged, OnTargetChanged);
    }

    private void OnDestroy()
    {
        EventBus.Unsubscribe(GameEvents.TargetChanged, OnTargetChanged);
    }

    private void OnTargetChanged(object payload)
    {
        Debug.Log("Camera received TargetChanged event with payload: " + payload);
        if (payload is Transform target && target != null)
        {
            currentTarget = target;
            lockMode = true;
        }
        else
        {
            // If target is null or not a Transform, follow the player
            currentTarget = player;
            lockMode = false;
        }
    }

    private void LateUpdate()
    {
        if (player == null)
            return;

        HandleZoomInput();

        Vector3 followPoint = player.position;
        if (lockMode && currentTarget != null)
        {
            followPoint = (player.position + currentTarget.position) * 0.5f;
        }

        Vector3 desiredPosition = followPoint + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * followSpeed);
        transform.rotation = Quaternion.Euler(30f, 45f, 0f);
    }

    private void HandleZoomInput()
    {
        if (InputManager.Instance != null && InputManager.Instance.IsZoomInPressedThisFrame())
        {
            zoomSize = Mathf.Max(5f, zoomSize - 0.5f);
        }
        else if (InputManager.Instance != null && InputManager.Instance.IsZoomOutPressedThisFrame())
        {
            zoomSize = Mathf.Min(8f, zoomSize + 0.5f);
        }

        cameraComponent.orthographicSize = Mathf.Lerp(cameraComponent.orthographicSize, zoomSize, Time.deltaTime * 8f);
    }
}

