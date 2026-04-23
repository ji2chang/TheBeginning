using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public class SpellNode
{
    [HideInInspector]
    public string nodeId = System.Guid.NewGuid().ToString("N");
    public string templateId;
    [HideInInspector]
    public ElementType element = ElementType.无;
    [HideInInspector]
    public KeyCode assignedKey = KeyCode.None;
    public List<SpellNode> children = new List<SpellNode>();
    [HideInInspector]
    public int depth;
    [HideInInspector]
    public int enhanceLevel;
    [HideInInspector]
    public ElementType embeddedGem = ElementType.无;

    // Compatibility fields for existing UI/editor.
    [HideInInspector]
    public string nodeName;
    [HideInInspector]
    public Sprite icon;
    [HideInInspector]
    public ElementType elementType = ElementType.无;
    [HideInInspector]
    public SpellShape shape = SpellShape.None;
    [HideInInspector]
    public SpellType spellType = SpellType.None;
    [HideInInspector]
    public SpellUtility utility = SpellUtility.None;
    [HideInInspector]
    public int spiritCost;
    [HideInInspector]
    public Key key = Key.None;
    [HideInInspector]
    public bool isParallelGroup;
    [HideInInspector]
    public float maxSimultaneousTime = 1f;
    [HideInInspector]
    public SpellEffect effect;

    public bool IsLeaf => children == null || children.Count == 0;

    public ElementType RuntimeElement => element != ElementType.无 ? element : elementType;

    public KeyCode GetRuntimeKey()
    {
        if (assignedKey != KeyCode.None) return assignedKey;
        if (key == Key.None) return KeyCode.None;
        return System.Enum.TryParse(key.ToString(), out KeyCode parsed) ? parsed : KeyCode.None;
    }

    public void ApplyDefinition(SpellNodeDefinition def)
    {
        if (def == null)
        {
            return;
        }

        templateId = def.nodeId;
        nodeName = def.nodeName;
        icon = def.icon;
        elementType = def.elementType;
        element = def.elementType;
        shape = def.shape;
        spellType = def.spellType;
        utility = def.utility;
        spiritCost = def.spiritCost;
        key = def.key;
        assignedKey = def.key == Key.None
            ? KeyCode.None
            : (System.Enum.TryParse(def.key.ToString(), out KeyCode parsed) ? parsed : KeyCode.None);
        isParallelGroup = def.isParallelGroup;
        maxSimultaneousTime = def.maxSimultaneousTime;
        effect = def.effect == null
            ? null
            : new SpellEffect
            {
                power = def.effect.power,
                range = def.effect.range,
                description = def.effect.description
            };
    }
}

[System.Serializable]
public class SpellEffect
{
    public int power = 1;
    public float range = 1f;
    public string description;
}
