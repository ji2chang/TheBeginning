using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class GongfaConnectionLine : MonoBehaviour
{
    [SerializeField] private RectTransform from;
    [SerializeField] private RectTransform to;
    [SerializeField] private float thickness = 4f;

    private RectTransform rect;

    public void Bind(RectTransform fromNode, RectTransform toNode)
    {
        from = fromNode;
        to = toNode;
        EnsureRect();
        RefreshLine();
    }

    private void Awake()
    {
        EnsureRect();
    }

    private void LateUpdate()
    {
        RefreshLine();
    }

    private void RefreshLine()
    {
        if (from == null || to == null)
        {
            return;
        }

        Vector2 a = from.anchoredPosition;
        Vector2 b = to.anchoredPosition;
        Vector2 dir = b - a;
        float len = dir.magnitude;
        if (len < 0.01f)
        {
            return;
        }

        rect.anchoredPosition = (a + b) * 0.5f;
        rect.sizeDelta = new Vector2(len, thickness);
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        rect.localRotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void EnsureRect()
    {
        if (rect == null)
        {
            rect = GetComponent<RectTransform>();
        }
    }
}
