using System.Collections.Generic;
using System.ComponentModel;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryPopup : UIView
{
    private static readonly Color SelectedTabColor = new Color32(255, 255, 255, 255);
    private static readonly Color NormalTabColor = new Color32(120, 135, 170, 255);

    [SerializeField] private TMP_Text _manaStoneText;
    [SerializeField] private Button _allTabButton;
    [SerializeField] private Button _swordTabButton;
    [SerializeField] private Button _helmetTabButton;
    [SerializeField] private Button _shieldTabButton;
    [SerializeField] private EquipmentItemListView _itemList;
    [SerializeField] private GameObject _emptyText;
    [SerializeField] private Button _singleDrawButton;
    [SerializeField] private TMP_Text _singleDrawCostText;
    [SerializeField] private Button _tenDrawButton;
    [SerializeField] private TMP_Text _tenDrawCostText;
    [SerializeField] private Button _closeButton;

    private readonly List<EquipmentItem> _drawResults = new List<EquipmentItem>();

    private InventoryPopupViewModel _viewModel;
    private bool _isShowingDrawResult;

    protected override bool OnCreate()
    {
        bool hasAllReferences = true;

        hasAllReferences &= UnityUtility.CheckReference(_manaStoneText, nameof(_manaStoneText), this);
        hasAllReferences &= UnityUtility.CheckReference(_allTabButton, nameof(_allTabButton), this);
        hasAllReferences &= UnityUtility.CheckReference(_swordTabButton, nameof(_swordTabButton), this);
        hasAllReferences &= UnityUtility.CheckReference(_helmetTabButton, nameof(_helmetTabButton), this);
        hasAllReferences &= UnityUtility.CheckReference(_shieldTabButton, nameof(_shieldTabButton), this);
        hasAllReferences &= UnityUtility.CheckReference(_itemList, nameof(_itemList), this);
        hasAllReferences &= UnityUtility.CheckReference(_emptyText, nameof(_emptyText), this);
        hasAllReferences &= UnityUtility.CheckReference(_singleDrawButton, nameof(_singleDrawButton), this);
        hasAllReferences &= UnityUtility.CheckReference(_singleDrawCostText, nameof(_singleDrawCostText), this);
        hasAllReferences &= UnityUtility.CheckReference(_tenDrawButton, nameof(_tenDrawButton), this);
        hasAllReferences &= UnityUtility.CheckReference(_tenDrawCostText, nameof(_tenDrawCostText), this);
        hasAllReferences &= UnityUtility.CheckReference(_closeButton, nameof(_closeButton), this);

        if (!hasAllReferences) { return false; }

        _allTabButton.onClick.AddListener(OnAllTabClicked);
        _swordTabButton.onClick.AddListener(OnSwordTabClicked);
        _helmetTabButton.onClick.AddListener(OnHelmetTabClicked);
        _shieldTabButton.onClick.AddListener(OnShieldTabClicked);
        _singleDrawButton.onClick.AddListener(OnSingleDrawClicked);
        _tenDrawButton.onClick.AddListener(OnTenDrawClicked);
        _closeButton.onClick.AddListener(Hide);
        _itemList.ItemClicked += OnItemClicked;

        return true;
    }

    protected override void OnShow()
    {
        transform.SetAsLastSibling();
        BindViewModel();
        RefreshAll();
    }

    protected override void OnHide()
    {
        ReleaseViewModel();
    }

    private void OnDestroy()
    {
        if (_allTabButton != null)
        {
            _allTabButton.onClick.RemoveListener(OnAllTabClicked);
        }

        if (_swordTabButton != null)
        {
            _swordTabButton.onClick.RemoveListener(OnSwordTabClicked);
        }

        if (_helmetTabButton != null)
        {
            _helmetTabButton.onClick.RemoveListener(OnHelmetTabClicked);
        }

        if (_shieldTabButton != null)
        {
            _shieldTabButton.onClick.RemoveListener(OnShieldTabClicked);
        }

        if (_singleDrawButton != null)
        {
            _singleDrawButton.onClick.RemoveListener(OnSingleDrawClicked);
        }

        if (_tenDrawButton != null)
        {
            _tenDrawButton.onClick.RemoveListener(OnTenDrawClicked);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Hide);
        }

        if (_itemList != null)
        {
            _itemList.ItemClicked -= OnItemClicked;
        }

        ReleaseViewModel();
    }

    private void BindViewModel()
    {
        ReleaseViewModel();

        _viewModel = new InventoryPopupViewModel();
        _viewModel.PropertyChanged += OnPropertyChanged;
    }

    private void ReleaseViewModel()
    {
        if (_viewModel == null) { return; }

        _viewModel.PropertyChanged -= OnPropertyChanged;
        _viewModel.Dispose();
        _viewModel = null;
    }

    private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(InventoryPopupViewModel.ManaStoneText):
                _manaStoneText.text = _viewModel.ManaStoneText;
                break;
            case nameof(InventoryPopupViewModel.CanSingleDraw):
            case nameof(InventoryPopupViewModel.CanTenDraw):
                RefreshDrawButtons();
                break;
            case nameof(InventoryPopupViewModel.Items):
                RefreshItems();
                break;
            case nameof(InventoryPopupViewModel.Filter):
                RefreshTabs();
                break;
        }
    }

    private void RefreshAll()
    {
        _manaStoneText.text = _viewModel.ManaStoneText;
        _singleDrawCostText.text = _viewModel.SingleDrawCostText;
        _tenDrawCostText.text = _viewModel.TenDrawCostText;

        RefreshDrawButtons();
        RefreshTabs();
        RefreshItems();
    }

    private void RefreshDrawButtons()
    {
        _singleDrawButton.interactable = _viewModel.CanSingleDraw;
        _tenDrawButton.interactable = _viewModel.CanTenDraw;
    }

    private void RefreshTabs()
    {
        EquipmentSlot? filter = _viewModel.Filter;

        SetTabColor(_allTabButton, !filter.HasValue);
        SetTabColor(_swordTabButton, filter == EquipmentSlot.Sword);
        SetTabColor(_helmetTabButton, filter == EquipmentSlot.Helmet);
        SetTabColor(_shieldTabButton, filter == EquipmentSlot.Shield);
    }

    private void RefreshItems()
    {
        _itemList.SetItems(_viewModel.Items, _viewModel);
        _emptyText.SetActive(_viewModel.Items.Count == 0);
    }

    private static void SetTabColor(Button tab, bool isSelected)
    {
        tab.image.color = isSelected ? SelectedTabColor : NormalTabColor;
    }

    private void OnAllTabClicked()
    {
        SetFilter(null);
    }

    private void OnSwordTabClicked()
    {
        SetFilter(EquipmentSlot.Sword);
    }

    private void OnHelmetTabClicked()
    {
        SetFilter(EquipmentSlot.Helmet);
    }

    private void OnShieldTabClicked()
    {
        SetFilter(EquipmentSlot.Shield);
    }

    private void SetFilter(EquipmentSlot? filter)
    {
        if (_viewModel == null) { return; }

        _viewModel.SetFilter(filter);
    }

    private void OnSingleDrawClicked()
    {
        Draw(EquipmentService.SingleDrawCount);
    }

    private void OnTenDrawClicked()
    {
        Draw(EquipmentService.TenDrawCount);
    }

    private void Draw(int count)
    {
        if (_viewModel == null || _isShowingDrawResult) { return; }

        if (!_viewModel.TryDraw(count, _drawResults)) { return; }

        _isShowingDrawResult = true;
        ShowGachaResultAsync(new List<EquipmentItem>(_drawResults)).Forget();
    }

    private void OnItemClicked(EquipmentItem item)
    {
        ShowDetailAsync(item).Forget();
    }

    private async UniTaskVoid ShowGachaResultAsync(List<EquipmentItem> results)
    {
        UIManager uiManager = UIManager.Instance;

        if (uiManager != null)
        {
            GachaResultPopup popup = await uiManager.ShowAsync<GachaResultPopup>();

            if (popup != null)
            {
                popup.Setup(results);
            }
        }

        _isShowingDrawResult = false;
    }

    private static async UniTaskVoid ShowDetailAsync(EquipmentItem item)
    {
        UIManager uiManager = UIManager.Instance;

        if (uiManager == null) { return; }

        EquipmentDetailPopup popup = await uiManager.ShowAsync<EquipmentDetailPopup>();

        if (popup == null) { return; }

        popup.Setup(item);
    }
}
