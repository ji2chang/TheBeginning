using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSpellScroll", menuName = "术法卷轴")]
public class SpellScroll : ScriptableObject
{
    public string scrollId;
    public string scrollName;
    public Sprite icon;
    public SpellNode rootNode;
    [HideInInspector] [SerializeField] private List<SpellNode> rootNodes = new List<SpellNode>();
    public float comboWindow = 1.0f;
    public int manaCost;
    public float cooldown;

    [Header("Editor/Legacy")]
    public bool isSystemSpell = true;

    // Legacy aliases for older scripts/assets.
    public string spellId
    {
        get => scrollId;
        set => scrollId = value;
    }

    public string spellName
    {
        get => scrollName;
        set => scrollName = value;
    }

    private void OnValidate()
    {
        if (rootNode == null && rootNodes != null && rootNodes.Count > 0)
        {
            rootNode = rootNodes[0];
        }
    }
}
