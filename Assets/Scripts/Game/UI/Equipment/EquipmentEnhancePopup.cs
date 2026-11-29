using System.ComponentModel;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentEnhancePopup : UIView
{
    [SerializeField] private EquipmentItemView _targetView;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _levelText;
    [SerializeField] private TMP_Text _optionText;
    [SerializeField] private TMP_Text _expText;
    [SerializeField] private EquipmentItemListView _materialList;
    [SerializeField] private TMP_Text _emptyText;
    [SerializeField] private Button _enhanceButton;
    [SerializeField] private Button _closeButton;

    private EquipmentEnhancePopupViewModel _viewModel;

    protected override bool OnCreate()
    {
        bool hasAllReferences = true;

        hasAllReferences &= UnityUtility.CheckReference(_targetView, nameof(_targetView), this);
        hasAllReferences &= UnityUtility.CheckReference(_nameText, nameof(_nameText), this);
        hasAllReferences &= UnityUtility.CheckReference(_levelText, nameof(_levelText), this);
        hasAllReferences &= UnityUtility.CheckReference(_optionText, nameof(_optionText), this);
        hasAllReferences &= UnityUtility.CheckReference(_expText, nameof(_expText), this);
        hasAllReferences &= UnityUtility.CheckReference(_materialList, nameof(_materialList), this);
        hasAllReferences &= UnityUtility.CheckReference(_emptyText, nameof(_emptyText), this);
        hasAllReferences &= UnityUtility.CheckReference(_enhanceButton, nameof(_enhanceButton), this);
        hasAllReferences &= UnityUtility.CheckReference(_closeButton, nameof(_closeButton), this);

        if (!hasAllReferences) { return false; }

        _enhanceButton.onClick.AddListener(OnEnhanceClicked);
        _closeButton.onClick.AddListener(Hide);
        _materialList.ItemClicked += OnMaterialClicked;

        return true;
    }

    protected override void OnShow()
    {
        transform.SetAsLastSibling();
    }

    protected override void OnHide()
    {
        ReleaseViewModel();
    }

    private void OnDestroy()
    {
        if (_enhanceButton != null)
        {
            _enhanceButton.onClick.RemoveListener(OnEnhanceClicked);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Hide);
        }

        if (_materialList != null)
        {
            _materialList.ItemClicked -= OnMaterialClicked;
        }

        ReleaseViewModel();
    }

    public void Setup(EquipmentItem target)
    {
        ReleaseViewModel();

        if (target == null || target.Data == null)
        {
            Hide();
            return;
        }

        _viewModel = new EquipmentEnhancePopupViewModel(target);
        _viewModel.PropertyChanged += OnPropertyChanged;

        RefreshAll();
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
            case nameof(EquipmentEnhancePopupViewModel.Candidates):
                if (!_viewModel.IsOwned)
                {
                    Hide();
                    return;
                }

                RefreshTarget();
                RefreshMaterials();
                break;
            case nameof(EquipmentEnhancePopupViewModel.SelectedExp):
                RefreshPreview();
                _materialList.RefreshStates(_viewModel);
                break;
        }
    }

    private void RefreshAll()
    {
        if (!_viewModel.IsOwned)
        {
            Hide();
            return;
        }

        _nameText.text = _viewModel.NameText;
        _nameText.color = _viewModel.GradeColor;

        RefreshTarget();
        RefreshMaterials();
        RefreshPreview();
    }

    private void RefreshTarget()
    {
        _targetView.Bind(_viewModel.Target, _viewModel.IsEquipped(_viewModel.Target), false);
    }

    private void RefreshMaterials()
    {
        _materialList.SetItems(_viewModel.Candidates, _viewModel);

        string emptyText = _viewModel.EmptyText;

        _emptyText.text = emptyText;
        _emptyText.gameObject.SetActive(!string.IsNullOrEmpty(emptyText));
    }

    private void RefreshPreview()
    {
        _levelText.text = _viewModel.LevelText;
        _optionText.text = _viewModel.OptionText;
        _expText.text = _viewModel.ExpText;
        _enhanceButton.interactable = _viewModel.CanEnhance;
    }

    private void OnMaterialClicked(EquipmentItem item)
    {
        if (_viewModel == null) { return; }

        _viewModel.Toggle(item);
    }

    private void OnEnhanceClicked()
    {
        if (_viewModel == null) { return; }

        _viewModel.Enhance();
    }
}
