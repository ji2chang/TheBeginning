using UnityEngine;

public class HD2DCameraController : MonoBehaviour
{
    public Transform player; // Reference to the player transform
    public float followSpeed = 5f;
    public float orthographicSize = 6f;
    public Vector3 offset = new Vector3(0f, 10f, -10f);

    private Camera cameraComponent;
    private Transform currentTarget;

    private void Awake()
    {
        cameraComponent = GetComponent<Camera>();
        cameraComponent.orthographic = true;
        cameraComponent.orthographicSize = orthographicSize;
        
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
        }
        else
        {
            // If target is null or not a Transform, follow the player
            currentTarget = player;
        }
    }

    private void LateUpdate()
    {
        if (player == null || currentTarget == null)
            return;

        Vector3 desiredPosition = currentTarget.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * followSpeed);
        transform.rotation = Quaternion.Euler(60f, 0f, 0f);
    }
}

