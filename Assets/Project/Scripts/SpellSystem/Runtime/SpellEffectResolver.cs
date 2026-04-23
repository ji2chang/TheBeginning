using UnityEngine;

public static class SpellEffectResolver
{
    public static void Resolve(SpellScroll spellScroll)
    {
        if (spellScroll == null)
            return;

        ResolveNode(spellScroll.rootNode);
    }

    private static void ResolveNode(SpellNode node)
    {
        if (node == null)
        {
            return;
        }

        ElementType element = node.RuntimeElement;
        switch (element)
        {
            case ElementType.Light:
                Debug.Log($"Resolve Light effect: {node.nodeName}");
                break;
            case ElementType.Dark:
                Debug.Log($"Resolve Dark effect: {node.nodeName}");
                break;
            case ElementType.Wood:
                Debug.Log($"Resolve Wood effect: {node.nodeName}");
                break;
            case ElementType.Fire:
                Debug.Log($"Resolve Fire effect: {node.nodeName}");
                break;
            case ElementType.Water:
                Debug.Log($"Resolve Water effect: {node.nodeName}");
                break;
            case ElementType.Thunder:
                Debug.Log($"Resolve Thunder effect: {node.nodeName}");
                break;
            case ElementType.Ice:
                Debug.Log($"Resolve Ice effect: {node.nodeName}");
                break;
            default:
                Debug.Log($"Resolve element {element} for {node.nodeName}");
                break;
        }

        foreach (var child in node.children)
        {
            ResolveNode(child);
        }
    }
}
