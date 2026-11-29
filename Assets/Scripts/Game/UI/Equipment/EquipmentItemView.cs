using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentItemView : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private Image _frameImage;
    [SerializeField] private Image _iconImage;
    [SerializeField] private TMP_Text _levelText;
    [SerializeField] private GameObject _equippedMark;
    [SerializeField] private GameObject _selectedMark;

    [Header("DefaultSprite")]
    [SerializeField] private Sprite _defaultSwordSprite;
    [SerializeField] private Sprite _defaultHelmetSprite;
    [SerializeField] private Sprite _defaultShieldSprite;

    private bool _isInitialized;
    private bool _hasAllReferences;

    public EquipmentItem Item { get; private set; }

    public event Action<EquipmentItem> Clicked;

    private void Awake()
    {
        Initialize();
    }

    private void OnDestroy()
    {
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnClicked);
        }

        Clicked = null;
    }

    public void Bind(EquipmentItem item, bool isEquipped, bool isSelected)
    {
        Initialize();

        if (!_hasAllReferences) { return; }

        if (item == null || item.Data == null)
        {
            Clear();
            return;
        }

        Item = item;

        _frameImage.color = EquipmentDisplay.GetGradeColor(item.Data.Grade);
        SetIcon(GetIconSprite(item.Data));
        _levelText.text = EquipmentDisplay.GetShortLevelText(item.Level);

        SetState(isEquipped, isSelected);
    }

    public void SetState(bool isEquipped, bool isSelected)
    {
        if (!_hasAllReferences) { return; }

        bool hasItem = Item != null;

        _equippedMark.SetActive(hasItem && isEquipped);
        _selectedMark.SetActive(hasItem && isSelected);
    }

    public void Clear()
    {
        Item = null;

        if (!_hasAllReferences) { return; }

        _frameImage.color = Color.white;
        SetIcon(null);
        _levelText.text = string.Empty;
        _equippedMark.SetActive(false);
        _selectedMark.SetActive(false);
    }

    private void Initialize()
    {
        if (_isInitialized) { return; }

        _isInitialized = true;

        bool hasAllReferences = true;

        hasAllReferences &= UnityUtility.CheckReference(_button, nameof(_button), this);
        hasAllReferences &= UnityUtility.CheckReference(_frameImage, nameof(_frameImage), this);
        hasAllReferences &= UnityUtility.CheckReference(_iconImage, nameof(_iconImage), this);
        hasAllReferences &= UnityUtility.CheckReference(_levelText, nameof(_levelText), this);
        hasAllReferences &= UnityUtility.CheckReference(_equippedMark, nameof(_equippedMark), this);
        hasAllReferences &= UnityUtility.CheckReference(_selectedMark, nameof(_selectedMark), this);
        hasAllReferences &= UnityUtility.CheckReference(_defaultSwordSprite, nameof(_defaultSwordSprite), this);
        hasAllReferences &= UnityUtility.CheckReference(_defaultHelmetSprite, nameof(_defaultHelmetSprite), this);
        hasAllReferences &= UnityUtility.CheckReference(_defaultShieldSprite, nameof(_defaultShieldSprite), this);

        _hasAllReferences = hasAllReferences;

        if (!hasAllReferences) { return; }

        _button.onClick.AddListener(OnClicked);
    }

    private void SetIcon(Sprite sprite)
    {
        _iconImage.sprite = sprite;
        _iconImage.enabled = sprite != null;
    }

    private Sprite GetIconSprite(EquipmentData data)
    {
        if (data.IconSprite != null)
        {
            return data.IconSprite;
        }

        return GetDefaultSprite(data.Slot);
    }

    private Sprite GetDefaultSprite(EquipmentSlot slot)
    {
        switch (slot)
        {
            case EquipmentSlot.Sword:
                return _defaultSwordSprite;
            case EquipmentSlot.Helmet:
                return _defaultHelmetSprite;
            case EquipmentSlot.Shield:
                return _defaultShieldSprite;
            default:
                return null;
        }
    }

    private void OnClicked()
    {
        if (Item == null) { return; }

        Clicked?.Invoke(Item);
    }
}
