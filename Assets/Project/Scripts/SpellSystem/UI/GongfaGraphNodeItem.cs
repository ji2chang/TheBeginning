using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GongfaGraphNodeItem : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private Image iconImage;
    [SerializeField] private Image selectionFrame;
    [SerializeField] private Toggle rootToggle;
    [SerializeField] private Button selectButton;

    private int runtimeId;
    private GongfaEditorPanel owner;

    public int RuntimeId => runtimeId;
    public RectTransform RectTransform => transform as RectTransform;

    public void Initialize(int id, SpellNode node, GongfaEditorPanel panel)
    {
        runtimeId = id;
        owner = panel;

        if (label != null)
        {
            label.text = node.nodeName;
        }

        if (iconImage != null)
        {
            iconImage.sprite = node.icon;
            iconImage.enabled = node.icon != null;
        }

        if (selectButton != null)
        {
            selectButton.onClick.RemoveAllListeners();
            selectButton.onClick.AddListener(() => owner.SelectGraphNode(runtimeId));
        }

        if (rootToggle != null)
        {
            rootToggle.onValueChanged.RemoveAllListeners();
            rootToggle.onValueChanged.AddListener(v =>
            {
                if (v)
                {
                    owner.SetRootNode(runtimeId);
                }
            });
        }

        SetSelected(false);
        SetRoot(false);
    }

    public void SetSelected(bool selected)
    {
        if (selectionFrame != null)
        {
            selectionFrame.enabled = selected;
        }
    }

    public void SetRoot(bool root)
    {
        if (rootToggle == null)
        {
            return;
        }

        rootToggle.SetIsOnWithoutNotify(root);
    }
}
