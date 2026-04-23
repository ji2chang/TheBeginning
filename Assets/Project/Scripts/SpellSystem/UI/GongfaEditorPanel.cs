using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GongfaEditorPanel : MonoBehaviour
{
    private sealed class RuntimeNode
    {
        public int id;
        public SpellNode data;
        public GongfaGraphNodeItem view;
        public readonly List<int> children = new List<int>();
    }

    [Header("References")]
    [SerializeField] private SpellLibraryRuntime spellLibrary;
    [SerializeField] private SpellCaster spellCaster;

    [Header("Panel")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Transform spellListRoot;
    [SerializeField] private GameObject spellListEntryPrefab;

    [Header("Palette (Right Node List)")]
    [SerializeField] private Transform nodePaletteRoot;
    [SerializeField] private GameObject nodePaletteItemPrefab;

    [Header("Graph Editor")]
    [SerializeField] private RectTransform editorCanvasRoot;
    [SerializeField] private GameObject graphNodePrefab;
    [SerializeField] private Transform graphNodeLayer;
    [SerializeField] private Transform connectionLayer;
    [SerializeField] private GameObject connectionLinePrefab;

    [Header("Controls")]
    [SerializeField] private TMP_InputField spellNameInput;
    [SerializeField] private Button connectModeButton;
    [SerializeField] private Button clearGraphButton;
    [SerializeField] private Button saveButton;
    [SerializeField] private Button createNewButton;
    [SerializeField] private TMP_Text graphPreviewText;
    [SerializeField] private TMP_Text ruleHintText;

    private readonly List<SpellNode> learnedNodeTemplates = new List<SpellNode>();
    private readonly Dictionary<int, RuntimeNode> runtimeNodes = new Dictionary<int, RuntimeNode>();
    private readonly List<GongfaConnectionLine> connectionLines = new List<GongfaConnectionLine>();

    private SpellScroll selectedSpell;
    private bool creatingNewSpell = true;
    private bool connectMode;
    private int nextRuntimeNodeId = 1;
    private int rootNodeId = -1;
    private int selectedNodeId = -1;
    private int pendingConnectFromId = -1;
    private Keyboard keyboard;

    private void Awake()
    {
        keyboard = Keyboard.current;
        if (connectModeButton != null) connectModeButton.onClick.AddListener(ToggleConnectMode);
        if (clearGraphButton != null) clearGraphButton.onClick.AddListener(ClearGraph);
        if (saveButton != null) saveButton.onClick.AddListener(SaveCurrentSpell);
        if (createNewButton != null) createNewButton.onClick.AddListener(EnterCreateMode);
        SetEditorVisible(false);
        RefreshAll();
    }

    private void Update()
    {
        if (keyboard == null)
        {
            keyboard = Keyboard.current;
        }

        bool togglePressed = keyboard != null
            ? keyboard.lKey.wasPressedThisFrame
            : Input.GetKeyDown(KeyCode.L);

        if (togglePressed)
        {
            SetEditorVisible(panelRoot == null || !panelRoot.activeSelf);
        }
    }

    public void TryDropTemplateToEditor(SpellNode templateNode, Vector2 screenPosition)
    {
        if (templateNode == null || editorCanvasRoot == null)
        {
            return;
        }

        if (!RectTransformUtility.RectangleContainsScreenPoint(editorCanvasRoot, screenPosition, null))
        {
            return;
        }

        RectTransformUtility.ScreenPointToLocalPointInRectangle(editorCanvasRoot, screenPosition, null, out var localPos);
        CreateGraphNode(templateNode, localPos);
    }

    public void SelectGraphNode(int nodeId)
    {
        if (!runtimeNodes.ContainsKey(nodeId))
        {
            return;
        }

        selectedNodeId = nodeId;
        foreach (var pair in runtimeNodes)
        {
            pair.Value.view.SetSelected(pair.Key == selectedNodeId);
        }

        if (!connectMode)
        {
            UpdateGraphPreview();
            return;
        }

        if (pendingConnectFromId < 0)
        {
            pendingConnectFromId = nodeId;
            SetRuleHint("已选择起点，请点击终点节点完成连接。");
            return;
        }

        if (pendingConnectFromId == nodeId)
        {
            pendingConnectFromId = -1;
            SetRuleHint("已取消连接。");
            return;
        }

        if (TryCreateEdge(pendingConnectFromId, nodeId))
        {
            pendingConnectFromId = -1;
        }

        UpdateGraphPreview();
    }

    public void SetRootNode(int nodeId)
    {
        if (!runtimeNodes.ContainsKey(nodeId))
        {
            return;
        }

        rootNodeId = nodeId;
        foreach (var pair in runtimeNodes)
        {
            pair.Value.view.SetRoot(pair.Key == rootNodeId);
        }

        UpdateGraphPreview();
    }

    private void SetEditorVisible(bool visible)
    {
        if (panelRoot != null)
        {
            panelRoot.SetActive(visible);
        }

        if (visible)
        {
            RefreshAll();
        }
    }

    private void RefreshAll()
    {
        if (spellLibrary == null)
        {
            return;
        }

        learnedNodeTemplates.Clear();
        learnedNodeTemplates.AddRange(spellLibrary.GetLearnedNodeTemplates());
        RebuildSpellList();
        RebuildNodePalette();
        UpdateNameInteractable();
        UpdateGraphPreview();
    }

    private void RebuildSpellList()
    {
        if (spellListRoot == null || spellListEntryPrefab == null || spellLibrary == null)
        {
            return;
        }

        foreach (Transform child in spellListRoot)
        {
            Destroy(child.gameObject);
        }

        foreach (var spell in spellLibrary.GetAllSpells())
        {
            if (spell == null)
            {
                continue;
            }

            var item = Instantiate(spellListEntryPrefab, spellListRoot);
            var text = item.GetComponentInChildren<TMP_Text>();
            if (text != null)
            {
                text.text = spell.isSystemSpell ? $"{spell.spellName} [系统]" : $"{spell.spellName} [玩家]";
            }

            var button = item.GetComponent<Button>();
            if (button != null)
            {
                var captured = spell;
                button.onClick.AddListener(() => SelectSpell(captured));
            }
        }
    }

    private void RebuildNodePalette()
    {
        if (nodePaletteRoot == null || nodePaletteItemPrefab == null)
        {
            return;
        }

        foreach (Transform child in nodePaletteRoot)
        {
            Destroy(child.gameObject);
        }

        foreach (var template in learnedNodeTemplates)
        {
            var item = Instantiate(nodePaletteItemPrefab, nodePaletteRoot);
            var dragItem = item.GetComponent<GongfaNodeTemplateDragItem>();
            if (dragItem != null)
            {
                dragItem.Initialize(template, this);
            }
        }
    }

    private void SelectSpell(SpellScroll spell)
    {
        selectedSpell = spell;
        creatingNewSpell = false;
        ClearGraph();

        if (spellNameInput != null)
        {
            spellNameInput.text = spell != null ? spell.spellName : string.Empty;
        }

        if (spell != null && spell.rootNode != null)
        {
            BuildGraphFromSavedNode(spell.rootNode, -1, new Vector2(0f, 0f), 0);
        }

        UpdateNameInteractable();
        UpdateGraphPreview();
    }

    private int BuildGraphFromSavedNode(SpellNode node, int parentId, Vector2 anchor, int depth)
    {
        var id = CreateGraphNode(node, anchor + new Vector2(depth * 170f, -depth * 80f), false);
        if (parentId >= 0)
        {
            TryCreateEdge(parentId, id);
        }
        else
        {
            SetRootNode(id);
        }

        foreach (var child in node.children)
        {
            BuildGraphFromSavedNode(child, id, anchor, depth + 1);
        }

        return id;
    }

    private void EnterCreateMode()
    {
        creatingNewSpell = true;
        selectedSpell = null;
        ClearGraph();
        if (spellNameInput != null)
        {
            spellNameInput.text = string.Empty;
        }
        UpdateNameInteractable();
        UpdateGraphPreview();
    }

    private void ToggleConnectMode()
    {
        connectMode = !connectMode;
        pendingConnectFromId = -1;
        SetRuleHint(connectMode ? "连接模式：依次点击起点和终点节点。" : "连接模式已关闭。");
    }

    private void UpdateNameInteractable()
    {
        if (spellNameInput != null)
        {
            spellNameInput.interactable = creatingNewSpell;
        }
    }

    private int CreateGraphNode(SpellNode template, Vector2 localPos, bool autoSelectRoot = true)
    {
        if (graphNodePrefab == null || graphNodeLayer == null)
        {
            return -1;
        }

        var go = Instantiate(graphNodePrefab, graphNodeLayer);
        var rect = go.transform as RectTransform;
        if (rect != null)
        {
            rect.anchoredPosition = localPos;
        }

        int id = nextRuntimeNodeId++;
        var runtime = new RuntimeNode
        {
            id = id,
            data = CloneTemplate(template)
        };

        runtime.view = go.GetComponent<GongfaGraphNodeItem>();
        if (runtime.view != null)
        {
            runtime.view.Initialize(id, runtime.data, this);
        }

        runtimeNodes[id] = runtime;
        if (rootNodeId < 0 && autoSelectRoot)
        {
            SetRootNode(id);
        }
        UpdateGraphPreview();
        return id;
    }

    private bool TryCreateEdge(int fromId, int toId)
    {
        if (!runtimeNodes.ContainsKey(fromId) || !runtimeNodes.ContainsKey(toId))
        {
            return false;
        }

        var fromNode = runtimeNodes[fromId];
        if (fromNode.children.Contains(toId))
        {
            SetRuleHint("该连接已存在。");
            return false;
        }

        fromNode.children.Add(toId);

        if (connectionLinePrefab != null && connectionLayer != null)
        {
            var lineGo = Instantiate(connectionLinePrefab, connectionLayer);
            var line = lineGo.GetComponent<GongfaConnectionLine>();
            if (line != null)
            {
                line.Bind(runtimeNodes[fromId].view.RectTransform, runtimeNodes[toId].view.RectTransform);
                connectionLines.Add(line);
            }
        }

        return true;
    }

    private void ClearGraph()
    {
        foreach (var pair in runtimeNodes)
        {
            if (pair.Value.view != null)
            {
                Destroy(pair.Value.view.gameObject);
            }
        }
        runtimeNodes.Clear();

        foreach (var line in connectionLines)
        {
            if (line != null)
            {
                Destroy(line.gameObject);
            }
        }
        connectionLines.Clear();

        selectedNodeId = -1;
        pendingConnectFromId = -1;
        rootNodeId = -1;
        connectMode = false;
        UpdateGraphPreview();
    }

    private void SaveCurrentSpell()
    {
        if (spellLibrary == null)
        {
            return;
        }

        if (rootNodeId < 0 || !runtimeNodes.ContainsKey(rootNodeId))
        {
            SetRuleHint("请指定一个根节点。");
            return;
        }

        SpellNode root = BuildSpellTreeFromRuntime(rootNodeId, new HashSet<int>());
        List<SpellNode> flat = FlattenTree(root);
        var report = SpellSynergyRules.Evaluate(flat);
        var scrollPreview = ScriptableObject.CreateInstance<SpellScroll>();
        scrollPreview.rootNode = root;
        var validation = SpellScrollValidator.Validate(scrollPreview);
        Destroy(scrollPreview);

        if (!validation.IsValid)
        {
            SetRuleHint("保存失败：" + string.Join("；", validation.Errors));
            return;
        }

        if (!report.IsValid)
        {
            SetRuleHint("保存失败：" + string.Join("；", report.Errors));
            return;
        }

        if (creatingNewSpell)
        {
            string spellName = spellNameInput != null ? spellNameInput.text : string.Empty;
            var created = spellLibrary.CreatePlayerSpellFromRoot(spellName, root, report.FinalCost);
            if (created == null)
            {
                SetRuleHint("保存失败：名称无效或规则不通过。");
                return;
            }

            selectedSpell = created;
            creatingNewSpell = false;
            UpdateNameInteractable();
            if (spellCaster != null)
            {
                spellCaster.activeSpellScroll = created;
            }
        }
        else
        {
            if (selectedSpell == null)
            {
                return;
            }

            if (!spellLibrary.UpdatePlayerSpellGraphFromRoot(selectedSpell, root, report.FinalCost))
            {
                SetRuleHint("系统功法不可编辑或规则不通过。");
                return;
            }

            if (spellCaster != null)
            {
                spellCaster.activeSpellScroll = selectedSpell;
            }
        }

        RebuildSpellList();
        SetRuleHint($"保存成功。基础 {report.BaseCost:0} / 最终 {report.FinalCost:0}");
    }

    private void UpdateGraphPreview()
    {
        if (graphPreviewText == null)
        {
            return;
        }

        graphPreviewText.text = $"节点数 {runtimeNodes.Count}，连接模式 {(connectMode ? "开" : "关")}，根节点 {(rootNodeId < 0 ? "未指定" : rootNodeId.ToString())}";

        if (runtimeNodes.Count == 0)
        {
            if (ruleHintText != null)
            {
                ruleHintText.text = "从右侧拖拽节点到编辑画布。";
            }
            return;
        }

        if (rootNodeId >= 0 && runtimeNodes.ContainsKey(rootNodeId))
        {
            var root = BuildSpellTreeFromRuntime(rootNodeId, new HashSet<int>());
            var flat = FlattenTree(root);
            var report = SpellSynergyRules.Evaluate(flat);
            var scrollPreview = ScriptableObject.CreateInstance<SpellScroll>();
            scrollPreview.rootNode = root;
            var validation = SpellScrollValidator.Validate(scrollPreview);
            Destroy(scrollPreview);

            if (!validation.IsValid)
            {
                SetRuleHint("结构错误：" + string.Join("；", validation.Errors));
                return;
            }

            if (report.IsValid)
            {
                SetRuleHint($"基础消耗 {report.BaseCost:0}  |  最终灵力 {report.FinalCost:0}");
            }
            else
            {
                SetRuleHint("禁配：" + string.Join("；", report.Errors));
            }
        }
    }

    private void SetRuleHint(string message)
    {
        if (ruleHintText != null)
        {
            ruleHintText.text = message;
        }
    }

    private SpellNode BuildSpellTreeFromRuntime(int nodeId, HashSet<int> visiting)
    {
        var runtime = runtimeNodes[nodeId];
        var cloned = CloneTemplate(runtime.data);

        if (visiting.Contains(nodeId))
        {
            return cloned;
        }

        visiting.Add(nodeId);
        foreach (var childId in runtime.children)
        {
            if (!runtimeNodes.ContainsKey(childId))
            {
                continue;
            }

            cloned.children.Add(BuildSpellTreeFromRuntime(childId, visiting));
        }
        visiting.Remove(nodeId);
        return cloned;
    }

    private static List<SpellNode> FlattenTree(SpellNode root)
    {
        var list = new List<SpellNode>();
        AppendNode(root, list);
        return list;
    }

    private static void AppendNode(SpellNode node, List<SpellNode> list)
    {
        if (node == null)
        {
            return;
        }

        list.Add(node);
        foreach (var child in node.children)
        {
            AppendNode(child, list);
        }
    }

    private static SpellNode CloneTemplate(SpellNode source)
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
            nodeId = source.nodeId,
            element = source.element,
            assignedKey = source.assignedKey,
            depth = source.depth,
            enhanceLevel = source.enhanceLevel,
            embeddedGem = source.embeddedGem,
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
}
