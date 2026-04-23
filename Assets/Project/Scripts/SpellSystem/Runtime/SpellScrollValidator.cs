using System.Collections.Generic;

public static class SpellScrollValidator
{
    public sealed class ValidationResult
    {
        public bool IsValid = true;
        public readonly List<string> Errors = new List<string>();
    }

    public static ValidationResult Validate(SpellScroll scroll)
    {
        var result = new ValidationResult();
        if (scroll == null)
        {
            result.IsValid = false;
            result.Errors.Add("卷轴为空。");
            return result;
        }

        SpellNode root = scroll.rootNode;
        if (root == null)
        {
            result.IsValid = false;
            result.Errors.Add("缺少根节点。");
            return result;
        }

        var visiting = new HashSet<string>();
        var visited = new HashSet<string>();
        ValidateNode(root, 0, visiting, visited, result);
        return result;
    }

    private static void ValidateNode(
        SpellNode node,
        int depth,
        HashSet<string> visiting,
        HashSet<string> visited,
        ValidationResult result)
    {
        if (node == null)
        {
            result.IsValid = false;
            result.Errors.Add("存在空节点引用。");
            return;
        }

        node.depth = depth;
        if (node.children != null && node.children.Count > 4)
        {
            result.IsValid = false;
            result.Errors.Add($"节点 {node.nodeId} 子节点超过 4 个。");
        }

        if (node.GetRuntimeKey() == UnityEngine.KeyCode.None)
        {
            result.IsValid = false;
            result.Errors.Add($"节点 {node.nodeId} 未绑定按键。");
        }

        string nodeKey = string.IsNullOrWhiteSpace(node.nodeId) ? node.GetHashCode().ToString() : node.nodeId;
        if (visiting.Contains(nodeKey))
        {
            result.IsValid = false;
            result.Errors.Add($"检测到循环引用: {node.nodeId}");
            return;
        }

        if (visited.Contains(nodeKey))
        {
            return;
        }

        // Element connection rule (minimal): parent/child cannot both be 无.
        if (depth == 0 && node.RuntimeElement == ElementType.无)
        {
            result.IsValid = false;
            result.Errors.Add("根节点必须指定元素。");
        }

        visiting.Add(nodeKey);
        visited.Add(nodeKey);
        if (node.children != null)
        {
            foreach (var child in node.children)
            {
                if (child != null && node.RuntimeElement == ElementType.无 && child.RuntimeElement == ElementType.无)
                {
                    result.IsValid = false;
                    result.Errors.Add("父子节点不可同时为无元素。");
                }

                ValidateNode(child, depth + 1, visiting, visited, result);
            }
        }
        visiting.Remove(nodeKey);
    }
}
