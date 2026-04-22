using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerAttribute))]
public class SpellCaster : MonoBehaviour
{
    public SpellScroll activeSpellScroll;

    private int currentRootIndex;
    private SpellNode currentNode;
    private List<Key> pendingParallelKeys = new List<Key>();
    private float parallelStartTime;
    private Keyboard keyboard;

    private void Awake()
    {
        keyboard = Keyboard.current;
    }

    private void Update()
    {
        if (keyboard == null)
            keyboard = Keyboard.current;

        if (activeSpellScroll == null || keyboard == null)
            return;

        HandleInput();
    }

    private void HandleInput()
    {
        if (currentNode == null)
        {
            if (activeSpellScroll.rootNodes.Count == 0)
                return;

            currentRootIndex = 0;
            currentNode = activeSpellScroll.rootNodes[currentRootIndex];
            EnterNode(currentNode);
        }

        if (currentNode.isParallelGroup)
        {
            HandleParallelGroup();
        }
        else
        {
            if (keyboard.anyKey.wasPressedThisFrame)
            {
                foreach (var keyControl in keyboard.allKeys)
                {
                    if (keyControl.wasPressedThisFrame && keyControl.keyCode != Key.None)
                    {
                        if (keyControl.keyCode == currentNode.key)
                        {
                            AdvanceToNextNode();
                        }
                        else
                        {
                            ResetSpellCast();
                        }
                        break;
                    }
                }
            }
        }
    }

    private void HandleParallelGroup()
    {
        if (keyboard == null)
            return;

        if (pendingParallelKeys.Count == 0)
        {
            parallelStartTime = Time.time;
        }

        foreach (var keyControl in keyboard.allKeys)
        {
            if (keyControl.wasPressedThisFrame && keyControl.keyCode != Key.None)
            {
                if (!pendingParallelKeys.Contains(keyControl.keyCode))
                {
                    pendingParallelKeys.Add(keyControl.keyCode);
                }
            }
        }

        if (pendingParallelKeys.Count > 0)
        {
            if (Time.time - parallelStartTime > currentNode.maxSimultaneousTime)
            {
                ResetSpellCast();
                return;
            }

            bool valid = pendingParallelKeys.Contains(currentNode.key);
            if (!valid)
            {
                ResetSpellCast();
                return;
            }

            if (pendingParallelKeys.Count >= currentNode.children.Count)
            {
                AdvanceToNextNode();
            }
        }
    }

    private void EnterNode(SpellNode node)
    {
        currentNode = node;
        pendingParallelKeys.Clear();
    }

    private void AdvanceToNextNode()
    {
        if (currentNode.children.Count == 0)
        {
            CastSpell();
            ResetSpellCast();
            return;
        }

        currentNode = currentNode.children[0];
        EnterNode(currentNode);
    }

    private void CastSpell()
    {
        EventBus.Publish(GameEvents.SpellCastStarted, activeSpellScroll);
        SpellEffectResolver.Resolve(activeSpellScroll);
        EventBus.Publish(GameEvents.SpellCastFinished, activeSpellScroll);
    }

    private void ResetSpellCast()
    {
        currentNode = null;
        pendingParallelKeys.Clear();
    }
}
