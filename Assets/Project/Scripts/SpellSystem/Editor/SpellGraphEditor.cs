#if UNITY_EDITOR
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

        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
        EditorGUILayout.LabelField("Spell Name", currentScroll.spellName);
        EditorGUILayout.LabelField("Mana Cost", currentScroll.manaCost.ToString());
        EditorGUILayout.Space();

        if (GUILayout.Button("Validate Spell Scroll"))
        {
            ValidateSpellScroll(currentScroll);
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Root Nodes", EditorStyles.boldLabel);
        if (currentScroll.rootNodes.Count == 0)
        {
            EditorGUILayout.HelpBox("This spell scroll does not contain any root nodes.", MessageType.Warning);
        }
        else
        {
            foreach (var node in currentScroll.rootNodes)
            {
                DrawNode(node, 0);
            }
        }

        EditorGUILayout.EndScrollView();
    }

    private void DrawNode(SpellNode node, int indent)
    {
        EditorGUI.indentLevel = indent;
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField(node.nodeName, EditorStyles.boldLabel);
        EditorGUILayout.LabelField("Key", node.key.ToString());
        EditorGUILayout.LabelField("Element", node.elementType.ToString());
        EditorGUILayout.LabelField("Parallel Group", node.isParallelGroup.ToString());
        EditorGUILayout.LabelField("Children", node.children.Count.ToString());
        EditorGUILayout.EndVertical();

        foreach (var child in node.children)
        {
            DrawNode(child, indent + 1);
        }
    }

    private void ValidateSpellScroll(SpellScroll scroll)
    {
        if (scroll.rootNodes.Count == 0)
        {
            Debug.LogWarning("SpellScroll validation failed: no root nodes.");
            return;
        }

        Debug.Log("SpellScroll validation passed.");
    }
}
#endif
