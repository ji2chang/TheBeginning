using UnityEngine;
using UnityEngine.UI;

public class LockOnIndicator : MonoBehaviour
{
    public Image indicatorImage; // Assign a circular black image in Inspector
    public PlayerLockOnLogic lockOnLogic; // Reference to the lock-on logic
    public Camera mainCamera; // Reference to the main camera

    private void Awake()
    {
        if (indicatorImage == null)
            indicatorImage = GetComponent<Image>();
        if (mainCamera == null)
            mainCamera = Camera.main;

        // Subscribe to target change event
        EventBus.Subscribe(GameEvents.TargetChanged, OnTargetChanged);
        indicatorImage.enabled = false; // Hide initially
    }

    private void OnDestroy()
    {
        EventBus.Unsubscribe(GameEvents.TargetChanged, OnTargetChanged);
    }

    private void Update()
    {
        if (lockOnLogic != null && lockOnLogic.IsLockedOn && lockOnLogic.CurrentTarget != null)
        {
            UpdateIndicatorPosition();
        }
        else
        {
            indicatorImage.enabled = false;
        }
    }

    private void OnTargetChanged(object payload)
    {
        if (payload is Transform target)
        {
            indicatorImage.enabled = true;
        }
        else
        {
            indicatorImage.enabled = false;
        }
    }

    private void UpdateIndicatorPosition()
    {
        if (lockOnLogic.CurrentTarget == null || mainCamera == null)
            return;

        Vector3 screenPos = mainCamera.WorldToScreenPoint(lockOnLogic.CurrentTarget.position);
        if (screenPos.z > 0) // Ensure target is in front of camera
        {
            indicatorImage.rectTransform.position = screenPos;
        }
        else
        {
            indicatorImage.enabled = false; // Hide if behind camera
        }
    }
}