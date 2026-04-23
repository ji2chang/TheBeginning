using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerAttribute))]
public class SpellCaster : MonoBehaviour
{
    public SpellScroll activeSpellScroll;
    public bool isCastingMode;
    public float castFailStunSeconds = 0.5f;

    private readonly Queue<KeyCode> inputBuffer = new Queue<KeyCode>();
    private readonly List<KeyCode> inputHistory = new List<KeyCode>();
    private readonly List<float> inputTimes = new List<float>();
    private float lastCastTime = -999f;
    private PlayerController playerController;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
    }

    private void Update()
    {
        if (activeSpellScroll == null || InputManager.Instance == null)
            return;

        if (!isCastingMode)
        {
            if (InputManager.Instance.IsSpellConfirmPressedThisFrame())
            {
                isCastingMode = true;
                inputBuffer.Clear();
                inputHistory.Clear();
                inputTimes.Clear();
                EventBus.Publish(GameEvents.OnSpellCastModeChanged, true);
            }
            return;
        }

        if (!TryCollectThisFrameKey(out KeyCode pressedKey))
        {
            return;
        }

        inputBuffer.Enqueue(pressedKey);
        inputHistory.Add(pressedKey);
        inputTimes.Add(Time.time);
        EventBus.Publish(GameEvents.OnSpellInputUpdated, new List<KeyCode>(inputHistory));
        TryValidateAndCast();
    }

    private void TryValidateAndCast()
    {
        if (Time.time - lastCastTime < activeSpellScroll.cooldown)
        {
            return;
        }

        SpellNode root = activeSpellScroll.rootNode;
        if (root == null)
        {
            FailCast();
            return;
        }

        Queue<KeyCode> validationBuffer = new Queue<KeyCode>(inputBuffer);
        Queue<float> timeBuffer = new Queue<float>(inputTimes);
        if (!ValidateNode(root, validationBuffer, timeBuffer))
        {
            return;
        }

        if (validationBuffer.Count > 0 || timeBuffer.Count > 0)
        {
            return;
        }

        SpellEffectResolver.Resolve(activeSpellScroll);
        EventBus.Publish(GameEvents.OnSpellCast, activeSpellScroll);
        lastCastTime = Time.time;
        isCastingMode = false;
        inputBuffer.Clear();
        inputHistory.Clear();
        inputTimes.Clear();
        EventBus.Publish(GameEvents.OnSpellCastModeChanged, false);
    }

    private bool ValidateNode(SpellNode node, Queue<KeyCode> buffer, Queue<float> timeBuffer)
    {
        if (node == null)
        {
            return false;
        }

        KeyCode expectedKey = node.GetRuntimeKey();
        if (buffer.Count == 0 || expectedKey == KeyCode.None || buffer.Peek() != expectedKey)
        {
            return false;
        }

        buffer.Dequeue();
        if (timeBuffer.Count == 0)
        {
            return false;
        }

        float currentNodeTime = timeBuffer.Dequeue();
        if (node.IsLeaf)
        {
            return true;
        }

        float previousTime = currentNodeTime;
        foreach (var child in node.children)
        {
            if (child == null)
            {
                return false;
            }

            if (timeBuffer.Count == 0)
            {
                return false;
            }

            float nextTime = timeBuffer.Peek();
            if (nextTime - previousTime > activeSpellScroll.comboWindow)
            {
                return false;
            }

            if (!ValidateNode(child, buffer, timeBuffer))
            {
                return false;
            }

            previousTime = nextTime;
        }

        return true;
    }

    private bool TryCollectThisFrameKey(out KeyCode key)
    {
        key = KeyCode.None;
        if (InputManager.Instance == null)
        {
            return false;
        }

        return InputManager.Instance.TryGetAnyPressedKeyThisFrame(out key);
    }

    private void FailCast()
    {
        isCastingMode = false;
        inputBuffer.Clear();
        inputHistory.Clear();
        inputTimes.Clear();
        EventBus.Publish(GameEvents.OnSpellCastModeChanged, false);
        if (playerController != null)
        {
            StartCoroutine(RecoverFromStun());
        }
    }

    private System.Collections.IEnumerator RecoverFromStun()
    {
        playerController.SetStunned(true);
        yield return new WaitForSeconds(castFailStunSeconds);
        playerController.SetStunned(false);
    }
}
