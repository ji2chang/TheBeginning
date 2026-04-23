#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class SpellGraphEditor : EditorWindow
{
    private SpellScroll currentScroll;
    private Vector2 scrollPosition;

    [MenuItem("Window/Spell System/Spell Graph Editor")]
    public static void OpenWindow()
    {
        GetWindow<SpellGraphEditor>("Spell Graph Editor");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Spell Graph Editor", EditorStyles.boldLabel);

        currentScroll = EditorGUILayout.ObjectField("Spell Scroll", currentScroll, typeof(SpellScroll), false) as SpellScroll;
        if (currentScroll == null)
        {
            EditorGUILayout.HelpBox("Select or create a SpellScroll asset to begin.", MessageType.Info);
            return;
        }

        EditorGUI.BeginChangeCheck();
        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
        currentScroll.spellName = EditorGUILayout.TextField("Spell Name", currentScroll.spellName);
        currentScroll.manaCost = EditorGUILayout.IntField("Mana Cost", currentScroll.manaCost);
        currentScroll.comboWindow = EditorGUILayout.FloatField("Combo Window", currentScroll.comboWindow);
        currentScroll.cooldown = EditorGUILayout.FloatField("Cooldown", currentScroll.cooldown);
        EditorGUILayout.Space();

        if (GUILayout.Button("Validate Spell Scroll"))
        {
            ValidateSpellScroll(currentScroll);
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Root Node", EditorStyles.boldLabel);
        if (currentScroll.rootNode == null && GUILayout.Button("Create Root Node"))
        {
            currentScroll.rootNode = new SpellNode();
        }

        SpellNode root = currentScroll.rootNode;
        if (root == null)
        {
            EditorGUILayout.HelpBox("This spell scroll does not contain root node.", MessageType.Warning);
        }
        else
        {
            DrawNode(root, 0, null, -1);
        }

        EditorGUILayout.EndScrollView();

        if (EditorGUI.EndChangeCheck())
        {
            EditorUtility.SetDirty(currentScroll);
        }
    }

    private void DrawNode(SpellNode node, int indent, List<SpellNode> parentChildren, int indexInParent)
    {
        EditorGUI.indentLevel = indent;
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField(string.IsNullOrWhiteSpace(node.nodeName) ? node.nodeId : node.nodeName, EditorStyles.boldLabel);

        node.nodeName = EditorGUILayout.TextField("Node Name", node.nodeName);
        node.assignedKey = (KeyCode)EditorGUILayout.EnumPopup("Assigned Key", node.assignedKey);
        node.element = (ElementType)EditorGUILayout.EnumPopup("Element", node.element);
        node.enhanceLevel = EditorGUILayout.IntField("Enhance Level", node.enhanceLevel);
        node.isParallelGroup = EditorGUILayout.Toggle("Parallel Group", node.isParallelGroup);
        node.maxSimultaneousTime = EditorGUILayout.FloatField("Max Simultaneous Time", node.maxSimultaneousTime);

        if (parentChildren != null && indexInParent >= 0 && GUILayout.Button("Remove Node"))
        {
            parentChildren.RemoveAt(indexInParent);
            EditorGUILayout.EndVertical();
            return;
        }

        if (GUILayout.Button("Add Child Node"))
        {
            node.children.Add(new SpellNode());
        }

        EditorGUILayout.LabelField("Children", node.children.Count.ToString());
        EditorGUILayout.EndVertical();

        for (int i = 0; i < node.children.Count; i++)
        {
            DrawNode(node.children[i], indent + 1, node.children, i);
        }
    }

    private void ValidateSpellScroll(SpellScroll scroll)
    {
        var result = SpellScrollValidator.Validate(scroll);
        if (!result.IsValid)
        {
            Debug.LogWarning("SpellScroll validation failed: " + string.Join(" | ", result.Errors));
            return;
        }

        Debug.Log("SpellScroll validation passed.");
    }
}
#endif
