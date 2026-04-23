using System.Collections.Generic;
using UnityEngine;

public static class SpellSynergyRules
{
    public sealed class SpellBuildReport
    {
        public bool IsValid = true;
        public float BaseCost;
        public float FinalCost;
        public readonly List<string> Errors = new List<string>();
        public readonly List<string> Bonuses = new List<string>();
        public readonly List<string> Penalties = new List<string>();
    }

    public static SpellBuildReport Evaluate(IReadOnlyList<SpellNode> chainNodes)
    {
        var report = new SpellBuildReport();
        if (chainNodes == null || chainNodes.Count == 0)
        {
            report.IsValid = false;
            report.Errors.Add("必须指定主节点并形成节点链。");
            return report;
        }

        bool hasElement = false;
        bool hasShape = false;
        bool hasLight = false;
        bool hasDark = false;
        bool hasArea = false;
        bool hasSpread = false;
        bool hasReplicate = false;
        bool hasMulti = false;
        bool hasControl = false;
        bool hasHeal = false;
        bool hasAttack = false;
        bool hasShield = false;
        bool hasDebuff = false;
        bool hasAura = false;
        bool hasSingle = false;
        bool hasFire = false;
        bool hasMetal = false;

        float cost = 0f;
        float multiplier = 1f;

        foreach (var node in chainNodes)
        {
            if (node == null)
            {
                continue;
            }

            ElementType element = node.RuntimeElement;
            hasElement |= element != ElementType.None;
            hasShape |= node.shape != SpellShape.None;

            hasLight |= element == ElementType.Light;
            hasDark |= element == ElementType.Dark;
            hasFire |= element == ElementType.Fire;
            hasMetal |= element == ElementType.Metal;

            hasArea |= node.spellType == SpellType.Area;
            hasSpread |= node.spellType == SpellType.Spread;
            hasReplicate |= node.spellType == SpellType.Replicate;
            hasMulti |= node.spellType == SpellType.Multi;
            hasSingle |= node.spellType == SpellType.Single;

            hasHeal |= node.utility == SpellUtility.Heal;
            hasAttack |= node.utility == SpellUtility.Attack;
            hasShield |= node.utility == SpellUtility.Shield;
            hasControl |= node.utility == SpellUtility.Control;
            hasDebuff |= node.utility == SpellUtility.Debuff;

            hasAura |= node.shape == SpellShape.Aura;

            cost += ResolveNodeCost(node);
        }

        report.BaseCost = cost;

        if (!hasElement)
        {
            report.IsValid = false;
            report.Errors.Add("至少需要一个元素节点（光/暗/五行）。");
        }

        if (!hasShape)
        {
            report.IsValid = false;
            report.Errors.Add("至少需要一个形态节点（波/光环/能量球）。");
        }

        if (hasLight && hasDark)
        {
            report.IsValid = false;
            report.Errors.Add("光与暗不可同时组合。");
        }

        if (hasHeal && hasAttack)
        {
            report.IsValid = false;
            report.Errors.Add("治疗与进攻不可在同一功法中并存。");
        }

        if (hasShield && hasDark && hasAttack)
        {
            report.IsValid = false;
            report.Errors.Add("护盾不可与暗系进攻联动（生存叠加过强）。");
        }

        if (hasAura && hasReplicate && hasArea)
        {
            report.IsValid = false;
            report.Errors.Add("光环 + 复制 + 范围 为禁配组合。");
        }

        if (hasControl && hasReplicate)
        {
            report.IsValid = false;
            report.Errors.Add("控制与复制不可同时使用。");
        }

        if (hasSpread && hasMulti && hasReplicate)
        {
            report.IsValid = false;
            report.Errors.Add("扩散 + 多体 + 复制 为禁配组合。");
        }

        // 增益联动
        if (hasLight && hasHeal)
        {
            report.Bonuses.Add("光 + 治疗：治疗效果提高并附加净化。");
            multiplier *= 1.15f;
        }

        if (hasDark && hasDebuff)
        {
            report.Bonuses.Add("暗 + 减益：减益强度提升。");
            multiplier *= 1.12f;
            report.Penalties.Add("暗 + 减益：额外灵力消耗增加。");
            multiplier *= 1.1f;
        }

        if (hasFire && hasSpread)
        {
            report.Bonuses.Add("火 + 扩散：扩散范围提升。");
            report.Penalties.Add("火 + 扩散：单次伤害略降，平衡群伤。");
            multiplier *= 1.08f;
        }

        if (hasMetal && hasSingle)
        {
            report.Bonuses.Add("金 + 单体：破甲/穿透收益提升。");
            multiplier *= 1.1f;
        }

        if (hasSingle && hasAttack)
        {
            report.Bonuses.Add("单体 + 进攻：最终伤害倍率提升。");
            multiplier *= 1.15f;
        }

        if (hasArea && hasControl)
        {
            report.Penalties.Add("范围 + 控制：控制时长降低。");
            multiplier *= 1.08f;
        }

        int highScaleCount = 0;
        if (hasArea) highScaleCount++;
        if (hasSpread) highScaleCount++;
        if (hasReplicate) highScaleCount++;
        if (highScaleCount >= 2)
        {
            report.Penalties.Add("高规模类型叠加：范围/扩散/复制出现多个，额外消耗。");
            multiplier *= 1.35f;
        }

        if (hasHeal && hasMulti)
        {
            report.Penalties.Add("多体 + 治疗：单目标治疗量衰减。");
            multiplier *= 1.05f;
        }

        if (hasAura && hasControl)
        {
            report.Penalties.Add("光环 + 控制：控制时长有上限。");
            multiplier *= 1.05f;
        }

        report.FinalCost = Mathf.Ceil(report.BaseCost * multiplier);
        return report;
    }

    private static int ResolveNodeCost(SpellNode node)
    {
        if (node.spiritCost > 0)
        {
            return node.spiritCost;
        }

        int total = 0;
        total += GetElementCost(node.RuntimeElement);
        total += GetShapeCost(node.shape);
        total += GetTypeCost(node.spellType);
        total += GetUtilityCost(node.utility);
        return Mathf.Max(1, total);
    }

    private static int GetElementCost(ElementType element)
    {
        switch (element)
        {
            case ElementType.Light: return 8;
            case ElementType.Dark: return 9;
            case ElementType.Wood: return 7;
            case ElementType.Fire: return 9;
            case ElementType.Earth: return 8;
            case ElementType.Metal: return 8;
            case ElementType.Water: return 7;
            default: return 0;
        }
    }

    private static int GetShapeCost(SpellShape shape)
    {
        switch (shape)
        {
            case SpellShape.Wave: return 6;
            case SpellShape.Aura: return 10;
            case SpellShape.EnergyBall: return 8;
            default: return 0;
        }
    }

    private static int GetTypeCost(SpellType type)
    {
        switch (type)
        {
            case SpellType.Area: return 9;
            case SpellType.Single: return 4;
            case SpellType.Multi: return 7;
            case SpellType.Spread: return 8;
            case SpellType.Replicate: return 12;
            default: return 0;
        }
    }

    private static int GetUtilityCost(SpellUtility utility)
    {
        switch (utility)
        {
            case SpellUtility.Heal: return 7;
            case SpellUtility.Attack: return 6;
            case SpellUtility.Shield: return 8;
            case SpellUtility.Control: return 9;
            case SpellUtility.Buff: return 8;
            case SpellUtility.Debuff: return 8;
            default: return 0;
        }
    }
}
