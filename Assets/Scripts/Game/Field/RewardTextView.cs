using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RewardTextView : MonoBehaviour
{
    private const string TextPrefix = "+";
    private const string ObjectName = "RewardText";

    private struct ActiveText
    {
        public TextMeshPro Text;
        public Vector3 StartPosition;
        public Color Color;
        public float Elapsed;
        public bool IsManaStone;
    }

    [SerializeField] private BlockField _blockField;
    [SerializeField] private TMP_FontAsset _font;

    [Header("Color")]
    [SerializeField] private Color _goldColor = new Color(1f, 0.85f, 0.2f, 1f);
    [SerializeField] private Color _manaStoneColor = new Color(0.35f, 0.75f, 1f, 1f);
    [SerializeField] private Color _outlineColor = new Color(0.08f, 0.06f, 0.1f, 1f);
    [SerializeField] private float _outlineWidth = 0.15f;
    [SerializeField] private float _faceDilate = 0.2f;

    [Header("Motion")]
    [SerializeField] private float _fontSize = 12f;
    [SerializeField] private float _manaStoneOffset = 0.5f;
    [SerializeField] private float _riseDistance = 0.6f;
    [SerializeField] private float _duration = 0.6f;
    [SerializeField] private float _fadeStartRatio = 0.5f;
    [SerializeField] private int _sortingOrder = 30;
    [SerializeField] private int _maxActiveCount = 30;

    private readonly List<ActiveText> _activeTexts = new List<ActiveText>();
    private readonly Stack<TextMeshPro> _idleTexts = new Stack<TextMeshPro>();

    private Material _outlineMaterial;

    private void Awake()
    {
        if (!UnityUtility.CheckReference(_blockField, nameof(_blockField), this))
        {
            enabled = false;
            return;
        }

        _blockField.GoldEarned += OnGoldEarned;
        _blockField.ManaStoneEarned += OnManaStoneEarned;
    }

    private void OnDestroy()
    {
        if (_blockField != null)
        {
            _blockField.GoldEarned -= OnGoldEarned;
            _blockField.ManaStoneEarned -= OnManaStoneEarned;
        }

        if (_outlineMaterial != null)
        {
            Destroy(_outlineMaterial);
        }
    }

    private void OnDisable()
    {
        ReleaseAll();
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;

        for (int i = _activeTexts.Count - 1; i >= 0; i--)
        {
            ActiveText active = _activeTexts[i];
            active.Elapsed += deltaTime;

            if (active.Text == null || active.Elapsed >= _duration)
            {
                Release(i);
                continue;
            }

            UpdateText(active);
            _activeTexts[i] = active;
        }
    }

    private void OnGoldEarned(Vector2 position, double gold)
    {
        Show(position, NumberUtility.Format(gold), _goldColor, false);
    }

    private void OnManaStoneEarned(Vector2 position, int amount)
    {
        Show(position + Vector2.up * _manaStoneOffset, NumberUtility.Format(amount), _manaStoneColor, true);
    }

    private void Show(Vector2 position, string amountText, Color color, bool isManaStone)
    {
        if (!isActiveAndEnabled || _maxActiveCount <= 0) { return; }

        if (!TryMakeRoom(isManaStone)) { return; }

        TextMeshPro text = GetText();
        text.text = TextPrefix + amountText;

        ActiveText active = new ActiveText
        {
            Text = text,
            StartPosition = position,
            Color = color,
            Elapsed = 0f,
            IsManaStone = isManaStone
        };

        UpdateText(active);
        _activeTexts.Add(active);
    }

    private bool TryMakeRoom(bool isManaStone)
    {
        if (_activeTexts.Count < _maxActiveCount) { return true; }

        int evictIndex = FindOldestGoldIndex();

        if (evictIndex < 0)
        {
            if (!isManaStone) { return false; }

            evictIndex = 0;
        }

        Release(evictIndex);
        return true;
    }

    private int FindOldestGoldIndex()
    {
        for (int i = 0; i < _activeTexts.Count; i++)
        {
            if (!_activeTexts[i].IsManaStone) { return i; }
        }

        return -1;
    }

    private void UpdateText(ActiveText active)
    {
        float progress = _duration > 0f ? Mathf.Clamp01(active.Elapsed / _duration) : 1f;
        float easedRise = 1f - (1f - progress) * (1f - progress);

        active.Text.transform.position = active.StartPosition + Vector3.up * (_riseDistance * easedRise);

        Color color = active.Color;
        color.a = active.Color.a * GetAlpha(progress);
        active.Text.color = color;
    }

    private float GetAlpha(float progress)
    {
        if (progress <= _fadeStartRatio) { return 1f; }

        return 1f - Mathf.InverseLerp(_fadeStartRatio, 1f, progress);
    }

    private TextMeshPro GetText()
    {
        while (_idleTexts.Count > 0)
        {
            TextMeshPro idle = _idleTexts.Pop();

            if (idle != null)
            {
                idle.gameObject.SetActive(true);
                return idle;
            }
        }

        return CreateText();
    }

    private TextMeshPro CreateText()
    {
        GameObject textObject = new GameObject(ObjectName);
        textObject.transform.SetParent(transform, false);

        TextMeshPro text = textObject.AddComponent<TextMeshPro>();

        if (_font != null)
        {
            text.font = _font;
        }

        Material outlineMaterial = GetOutlineMaterial(text);

        if (outlineMaterial != null)
        {
            text.fontSharedMaterial = outlineMaterial;
        }

        text.fontSize = _fontSize;
        text.alignment = TextAlignmentOptions.Center;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.raycastTarget = false;
        text.sortingOrder = _sortingOrder;

        return text;
    }

    private Material GetOutlineMaterial(TextMeshPro text)
    {
        if (_outlineMaterial != null) { return _outlineMaterial; }

        Material source = text.fontSharedMaterial;

        if (source == null) { return null; }

        _outlineMaterial = new Material(source);
        _outlineMaterial.name = ObjectName + "Outline";
        _outlineMaterial.EnableKeyword(ShaderUtilities.Keyword_Outline);
        _outlineMaterial.SetColor(ShaderUtilities.ID_OutlineColor, _outlineColor);
        _outlineMaterial.SetFloat(ShaderUtilities.ID_OutlineWidth, _outlineWidth);
        _outlineMaterial.SetFloat(ShaderUtilities.ID_FaceDilate, _faceDilate);

        return _outlineMaterial;
    }

    private void Release(int index)
    {
        TextMeshPro text = _activeTexts[index].Text;
        _activeTexts.RemoveAt(index);

        if (text == null) { return; }

        text.gameObject.SetActive(false);
        _idleTexts.Push(text);
    }

    private void ReleaseAll()
    {
        for (int i = _activeTexts.Count - 1; i >= 0; i--)
        {
            Release(i);
        }
    }
}
