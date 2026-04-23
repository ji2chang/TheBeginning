#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(SpellScroll))]
public class SpellScrollInspector : Editor
{
    private const string NodeFolder = "Assets/Project/Data/Nodes";
    private readonly List<SpellNodeDefinition> definitions = new List<SpellNodeDefinition>();
    private readonly List<string> definitionLabels = new List<string>();

    public override void OnInspectorGUI()
    {
        var scroll = (SpellScroll)target;
        ReloadDefinitions();

        EditorGUI.BeginChangeCheck();

        scroll.scrollId = EditorGUILayout.TextField("Scroll Id", scroll.scrollId);
        scroll.scrollName = EditorGUILayout.TextField("Scroll Name", scroll.scrollName);
        scroll.icon = (Sprite)EditorGUILayout.ObjectField("Icon", scroll.icon, typeof(Sprite), false);
        scroll.comboWindow = EditorGUILayout.FloatField("Combo Window", scroll.comboWindow);
        scroll.manaCost = EditorGUILayout.IntField("Mana Cost", scroll.manaCost);
        scroll.cooldown = EditorGUILayout.FloatField("Cooldown", scroll.cooldown);
        scroll.isSystemSpell = EditorGUILayout.Toggle("Is System Spell", scroll.isSystemSpell);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Root Node", EditorStyles.boldLabel);
        if (scroll.rootNode == null)
        {
            if (GUILayout.Button("Create Root Node"))
            {
                Undo.RecordObject(scroll, "Create Root Node");
                scroll.rootNode = new SpellNode();
            }
        }
        else
        {
            DrawNode(scroll.rootNode, 0, null, -1);
            if (GUILayout.Button("Resync All Nodes From Definitions"))
            {
                ResyncNodeTree(scroll.rootNode);
            }
        }

        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(scroll, "Edit Spell Scroll");
            EditorUtility.SetDirty(scroll);
        }
    }

    private void DrawNode(SpellNode node, int indent, List<SpellNode> parentChildren, int indexInParent)
    {
        if (node == null)
        {
            return;
        }

        EditorGUI.indentLevel = indent;
        EditorGUILayout.BeginVertical("box");

        EditorGUILayout.LabelField(string.IsNullOrWhiteSpace(node.templateId) ? "Node" : $"Node ({node.templateId})", EditorStyles.boldLabel);
        node.templateId = DrawDefinitionPopup(node.templateId);
        ApplyDefinitionIfFound(node);

        EditorGUILayout.LabelField("Instance Id", node.nodeId);
        EditorGUILayout.LabelField("Children", node.children.Count.ToString());

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Add Child"))
        {
            node.children.Add(new SpellNode());
        }

        if (parentChildren != null && indexInParent >= 0 && GUILayout.Button("Remove"))
        {
            parentChildren.RemoveAt(indexInParent);
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndVertical();
            return;
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.EndVertical();

        for (int i = 0; i < node.children.Count; i++)
        {
            DrawNode(node.children[i], indent + 1, node.children, i);
        }
    }

    private string DrawDefinitionPopup(string currentId)
    {
        if (definitions.Count == 0)
        {
            EditorGUILayout.HelpBox($"未在 {NodeFolder} 找到节点模板。", MessageType.Warning);
            return EditorGUILayout.TextField("Node Id", currentId);
        }

        int selected = 0;
        for (int i = 0; i < definitions.Count; i++)
        {
            if (definitions[i] != null && definitions[i].nodeId == currentId)
            {
                selected = i + 1;
                break;
            }
        }

        int next = EditorGUILayout.Popup("Node Id", selected, definitionLabels.ToArray());
        if (next <= 0)
        {
            return string.Empty;
        }

        var def = definitions[next - 1];
        return def != null ? def.nodeId : string.Empty;
    }

    private void ApplyDefinitionIfFound(SpellNode node)
    {
        if (string.IsNullOrWhiteSpace(node.templateId))
        {
            return;
        }

        var def = definitions.Find(d => d != null && d.nodeId == node.templateId);
        if (def == null)
        {
            return;
        }

        node.ApplyDefinition(def);
    }

    private void ResyncNodeTree(SpellNode node)
    {
        if (node == null)
        {
            return;
        }

        ApplyDefinitionIfFound(node);
        for (int i = 0; i < node.children.Count; i++)
        {
            ResyncNodeTree(node.children[i]);
        }
    }

    private void ReloadDefinitions()
    {
        definitions.Clear();
        definitionLabels.Clear();
        definitionLabels.Add("<None>");

        string[] guids = AssetDatabase.FindAssets("t:SpellNodeDefinition", new[] { NodeFolder });
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var def = AssetDatabase.LoadAssetAtPath<SpellNodeDefinition>(path);
            if (def == null || string.IsNullOrWhiteSpace(def.nodeId))
            {
                continue;
            }

            definitions.Add(def);
            definitionLabels.Add($"{def.nodeId} ({def.name})");
        }
    }
}
#endif
