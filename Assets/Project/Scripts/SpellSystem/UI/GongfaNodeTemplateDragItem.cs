using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GongfaNodeTemplateDragItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private Image iconImage;

    private SpellNode templateNode;
    private GongfaEditorPanel owner;
    private RectTransform dragGhost;
    private Canvas rootCanvas;

    public void Initialize(SpellNode nodeTemplate, GongfaEditorPanel panel)
    {
        templateNode = nodeTemplate;
        owner = panel;

        if (label != null)
        {
            label.text = nodeTemplate.nodeName;
        }

        if (iconImage != null)
        {
            iconImage.sprite = nodeTemplate.icon;
            iconImage.enabled = nodeTemplate.icon != null;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (templateNode == null)
        {
            return;
        }

        rootCanvas = GetComponentInParent<Canvas>();
        if (rootCanvas == null)
        {
            return;
        }

        var ghost = new GameObject("DragGhost", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
        ghost.transform.SetParent(rootCanvas.transform, false);
        dragGhost = ghost.GetComponent<RectTransform>();
        dragGhost.sizeDelta = new Vector2(42f, 42f);

        var image = ghost.GetComponent<Image>();
        image.raycastTarget = false;
        image.sprite = templateNode.icon;
        image.color = templateNode.icon == null ? new Color(1f, 1f, 1f, 0.5f) : Color.white;

        var group = ghost.GetComponent<CanvasGroup>();
        group.blocksRaycasts = false;

        UpdateGhostPosition(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        UpdateGhostPosition(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (owner != null && templateNode != null)
        {
            owner.TryDropTemplateToEditor(templateNode, eventData.position);
        }

        if (dragGhost != null)
        {
            Destroy(dragGhost.gameObject);
            dragGhost = null;
        }
    }

    private void UpdateGhostPosition(PointerEventData eventData)
    {
        if (dragGhost == null || rootCanvas == null)
        {
            return;
        }

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rootCanvas.transform as RectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out var localPoint
        );
        dragGhost.localPosition = localPoint;
    }
}
