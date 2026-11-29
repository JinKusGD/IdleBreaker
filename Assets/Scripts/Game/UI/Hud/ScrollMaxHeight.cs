using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class ScrollMaxHeight : UIBehaviour, ILayoutElement
{
    [SerializeField] private RectTransform _content;
    [SerializeField, Min(0f)] private float _maxHeight = 534f;

    private float _lastContentHeight = -1f;

    public float minWidth
    {
        get { return -1f; }
    }

    public float preferredWidth
    {
        get { return -1f; }
    }

    public float flexibleWidth
    {
        get { return -1f; }
    }

    public float minHeight
    {
        get { return preferredHeight; }
    }

    public float preferredHeight
    {
        get
        {
            if (_content == null) { return _maxHeight; }

            return Mathf.Min(LayoutUtility.GetPreferredHeight(_content), _maxHeight);
        }
    }

    public float flexibleHeight
    {
        get { return -1f; }
    }

    public int layoutPriority
    {
        get { return 1; }
    }

    public void CalculateLayoutInputHorizontal() { }

    public void CalculateLayoutInputVertical() { }

    protected override void OnEnable()
    {
        base.OnEnable();
        _lastContentHeight = -1f;
        SetDirty();
    }

    private void LateUpdate()
    {
        if (_content == null) { return; }

        float contentHeight = LayoutUtility.GetPreferredHeight(_content);

        if (Mathf.Approximately(contentHeight, _lastContentHeight)) { return; }

        _lastContentHeight = contentHeight;
        SetDirty();
    }

    private void SetDirty()
    {
        if (!IsActive()) { return; }

        LayoutRebuilder.MarkLayoutForRebuild((RectTransform)transform);
    }
}
