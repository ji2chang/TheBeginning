using System;
using System.Collections.Generic;
using UnityEngine;

public class SpellLibraryRuntime : MonoBehaviour
{
    [Header("System Spells (Read-Only)")]
    [SerializeField] private List<SpellScroll> systemSpells = new List<SpellScroll>();

    [Header("Player Custom Spells")]
    [SerializeField] private List<SpellScroll> playerSpells = new List<SpellScroll>();

    [Header("Learned Spells (Node Source)")]
    [SerializeField] private List<SpellScroll> learnedSpells = new List<SpellScroll>();

    public IReadOnlyList<SpellScroll> SystemSpells => systemSpells;
    public IReadOnlyList<SpellScroll> PlayerSpells => playerSpells;

    private readonly Dictionary<string, SpellScroll> byId = new Dictionary<string, SpellScroll>();

    private void Awake()
    {
        InitializeSpellIds();
    }

    public List<SpellScroll> GetAllSpells()
    {
        var all = new List<SpellScroll>(systemSpells.Count + playerSpells.Count);
        all.AddRange(systemSpells);
        all.AddRange(playerSpells);
        return all;
    }

    public List<SpellNode> GetLearnedNodeTemplates()
    {
        var result = new List<SpellNode>();
        var seen = new HashSet<string>(StringComparer.Ordinal);

        foreach (var scroll in learnedSpells)
        {
            if (scroll == null)
            {
                continue;
            }

            CollectNodeTemplates(scroll.rootNode, result, seen);
        }

        return result;
    }

    public SpellScroll CreatePlayerSpell(string spellName, List<SpellNode> chainNodes)
    {
        if (string.IsNullOrWhiteSpace(spellName))
        {
            return null;
        }

        var report = SpellSynergyRules.Evaluate(chainNodes);
        if (!report.IsValid)
        {
            return null;
        }

        var scroll = ScriptableObject.CreateInstance<SpellScroll>();
        scroll.spellId = Guid.NewGuid().ToString("N");
        scroll.spellName = spellName.Trim();
        scroll.isSystemSpell = false;
        scroll.rootNode = BuildRootNode(chainNodes);
        scroll.manaCost = Mathf.RoundToInt(report.FinalCost);

        playerSpells.Add(scroll);
        byId[scroll.spellId] = scroll;
        return scroll;
    }

    public SpellScroll CreatePlayerSpellFromRoot(string spellName, SpellNode rootNode, float finalCost)
    {
        if (string.IsNullOrWhiteSpace(spellName) || rootNode == null)
        {
            return null;
        }

        var scroll = ScriptableObject.CreateInstance<SpellScroll>();
        scroll.spellId = Guid.NewGuid().ToString("N");
        scroll.spellName = spellName.Trim();
        scroll.isSystemSpell = false;
        scroll.rootNode = CloneNodeDeep(rootNode);
        scroll.manaCost = Mathf.RoundToInt(finalCost);

        var validation = SpellScrollValidator.Validate(scroll);
        if (!validation.IsValid)
        {
            return null;
        }

        playerSpells.Add(scroll);
        byId[scroll.spellId] = scroll;
        return scroll;
    }

    public bool UpdatePlayerSpellGraph(SpellScroll target, List<SpellNode> chainNodes)
    {
        if (target == null || target.isSystemSpell)
        {
            return false;
        }

        var report = SpellSynergyRules.Evaluate(chainNodes);
        if (!report.IsValid)
        {
            return false;
        }

        target.rootNode = BuildRootNode(chainNodes);
        target.manaCost = Mathf.RoundToInt(report.FinalCost);
        return true;
    }

    public bool UpdatePlayerSpellGraphFromRoot(SpellScroll target, SpellNode rootNode, float finalCost)
    {
        if (target == null || target.isSystemSpell || rootNode == null)
        {
            return false;
        }

        target.rootNode = CloneNodeDeep(rootNode);
        target.manaCost = Mathf.RoundToInt(finalCost);
        return SpellScrollValidator.Validate(target).IsValid;
    }

    private void InitializeSpellIds()
    {
        byId.Clear();
        MarkAndRegister(systemSpells, true);
        MarkAndRegister(playerSpells, false);
    }

    private void MarkAndRegister(List<SpellScroll> list, bool systemSpell)
    {
        foreach (var scroll in list)
        {
            if (scroll == null)
            {
                continue;
            }

            if (string.IsNullOrWhiteSpace(scroll.spellId))
            {
                scroll.spellId = Guid.NewGuid().ToString("N");
            }

            scroll.isSystemSpell = systemSpell;
            byId[scroll.spellId] = scroll;
        }
    }

    private static SpellNode BuildRootNode(List<SpellNode> chainNodes)
    {
        if (chainNodes == null || chainNodes.Count == 0)
        {
            return null;
        }

        var cloned = new List<SpellNode>(chainNodes.Count);
        foreach (var node in chainNodes)
        {
            cloned.Add(CloneNodeWithoutChildren(node));
        }

        for (int i = 0; i < cloned.Count - 1; i++)
        {
            cloned[i].children.Add(cloned[i + 1]);
        }

        return cloned[0];
    }

    private static SpellNode CloneNodeWithoutChildren(SpellNode source)
    {
        return new SpellNode
        {
            nodeName = source.nodeName,
            icon = source.icon,
            elementType = source.elementType,
            shape = source.shape,
            spellType = source.spellType,
            utility = source.utility,
            spiritCost = source.spiritCost,
            key = source.key,
            isParallelGroup = source.isParallelGroup,
            maxSimultaneousTime = source.maxSimultaneousTime,
            effect = source.effect == null
                ? null
                : new SpellEffect
                {
                    power = source.effect.power,
                    range = source.effect.range,
                    description = source.effect.description
                },
            children = new List<SpellNode>()
        };
    }

    private static SpellNode CloneNodeDeep(SpellNode source)
    {
        var node = CloneNodeWithoutChildren(source);
        foreach (var child in source.children)
        {
            node.children.Add(CloneNodeDeep(child));
        }
        return node;
    }

    private static void CollectNodeTemplates(SpellNode node, List<SpellNode> result, HashSet<string> seen)
    {
        if (node == null)
        {
            return;
        }

        var key = node.nodeName + "|" + node.elementType + "|" + node.key;
        if (!seen.Contains(key))
        {
            seen.Add(key);
            result.Add(CloneNodeWithoutChildren(node));
        }

        foreach (var child in node.children)
        {
            CollectNodeTemplates(child, result, seen);
        }
    }
}
