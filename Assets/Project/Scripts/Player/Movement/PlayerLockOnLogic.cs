using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerController))]
public class PlayerLockOnLogic : MonoBehaviour
{
    public float lockDistance = 4f;
    public float distanceStep = 1f;
    public float orbitSpeed = 120f;
    public float maxTargetSwitchDistance = 20f;

    private Transform currentTarget;
    private bool isLockedOn;
    private Keyboard keyboard;
    public Camera gameCamera;

    public bool IsLockedOn => isLockedOn;
    public Transform CurrentTarget => currentTarget;

    private void Awake()
    {
        keyboard = Keyboard.current;
        if (gameCamera == null)
            gameCamera = Camera.main;
    }

    private void Update()
    {
        if (keyboard == null)
            keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        if (gameCamera == null)
            gameCamera = Camera.main;

        if (keyboard[Key.K].wasPressedThisFrame)
        {
            if (isLockedOn)
            {
                ClearLock();
            }
            else
            {
                TryLockFirstVisibleEnemy();
            }
        }

        if (!isLockedOn)
            return;

        if (currentTarget == null || !IsInCameraView(transform.position))
        {
            ClearLock();
            return;
        }

        HandleTargetSwitch();
        HandleDistanceAdjust();
        UpdateOrbitalMovement();
    }

    private void HandleTargetSwitch()
    {
        if (keyboard[Key.Tab].wasPressedThisFrame)
        {
            var visibleEnemies = GetVisibleEnemies();
            if (visibleEnemies.Length == 0)
                return;

            Transform oldTarget = currentTarget;
            int nextIndex = 0;
            if (currentTarget != null)
            {
                for (int i = 0; i < visibleEnemies.Length; i++)
                {
                    if (visibleEnemies[i].transform == currentTarget)
                    {
                        nextIndex = (i + 1) % visibleEnemies.Length;
                        break;
                    }
                }
            }
            
            currentTarget = visibleEnemies[nextIndex].transform;
            
            // Only publish event if target actually changed
            if (oldTarget != currentTarget)
            {
                EventBus.Publish(GameEvents.TargetChanged, currentTarget);
                Debug.Log($"Target switched to {currentTarget.name}");
            }
        }
    }

    private void HandleDistanceAdjust()
    {
        if (keyboard[Key.Equals].wasPressedThisFrame || keyboard[Key.NumpadPlus].wasPressedThisFrame)
        {
            lockDistance += distanceStep;
        }
        else if (keyboard[Key.Minus].wasPressedThisFrame || keyboard[Key.NumpadMinus].wasPressedThisFrame)
        {
            lockDistance = Mathf.Max(1f, lockDistance - distanceStep);
        }
    }

    private void TryLockFirstVisibleEnemy()
    {
        var visibleEnemies = GetVisibleEnemies();
        if (visibleEnemies.Length == 0)
        {
            Debug.Log("No visible enemies available for lock-on.");
            return;
        }

        currentTarget = visibleEnemies[0].transform;
        isLockedOn = true;
        EventBus.Publish(GameEvents.TargetChanged, currentTarget);
        Debug.Log($"Lock-on enabled to {currentTarget.name}");
    }

    public void ClearLock()
    {
        isLockedOn = false;
        currentTarget = null;
        EventBus.Publish(GameEvents.TargetChanged, null);
        Debug.Log("Lock-on cleared.");
    }

    private EnemyTarget[] GetVisibleEnemies()
    {
        if (gameCamera == null)
            return new EnemyTarget[0];

        var enemies = FindObjectsByType<EnemyTarget>(FindObjectsSortMode.None);
        var visibleList = new System.Collections.Generic.List<EnemyTarget>();
        foreach (var enemy in enemies)
        {
            if (!IsInCameraView(enemy.transform.position))
                continue;

            float distanceToPlayer = Vector3.Distance(transform.position, enemy.transform.position);
            if (distanceToPlayer <= maxTargetSwitchDistance)
            {
                visibleList.Add(enemy);
            }
        }
        return visibleList.ToArray();
    }

    private bool IsInCameraView(Vector3 worldPosition)
    {
        if (gameCamera == null)
            return false;

        Vector3 viewportPoint = gameCamera.WorldToViewportPoint(worldPosition);
        return viewportPoint.z > 0f && viewportPoint.x >= 0f && viewportPoint.x <= 1f && viewportPoint.y >= 0f && viewportPoint.y <= 1f;
    }

    private void UpdateOrbitalMovement()
    {
        if (currentTarget == null)
            return;

        Vector3 toTarget = currentTarget.position - transform.position;
        float currentDistance = toTarget.magnitude;

        // Adjust distance with W/S keys
        if (keyboard[Key.W].isPressed)
        {
            currentDistance -= orbitSpeed * Time.deltaTime * 0.1f;
        }
        else if (keyboard[Key.S].isPressed)
        {
            currentDistance += orbitSpeed * Time.deltaTime * 0.1f;
        }

        currentDistance = Mathf.Max(1f, currentDistance); // Minimum distance

        // Orbit with A/D keys
        if (keyboard[Key.A].isPressed || keyboard[Key.D].isPressed)
        {
            float direction = keyboard[Key.A].isPressed ? -1f : 1f;
            transform.RotateAround(currentTarget.position, Vector3.up, direction * orbitSpeed * Time.deltaTime);
        }
        else
        {
            // Maintain distance when not orbiting
            Vector3 directionToTarget = toTarget.normalized;
            Vector3 newPosition = currentTarget.position - directionToTarget * currentDistance;
            transform.position = newPosition;
        }
    }
}
