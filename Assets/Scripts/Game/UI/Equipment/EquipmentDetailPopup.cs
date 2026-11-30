using System.ComponentModel;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentDetailPopup : UIView
{
    [SerializeField] private EquipmentItemView _itemView;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _gradeText;
    [SerializeField] private TMP_Text _levelText;
    [SerializeField] private TMP_Text _expText;
    [SerializeField] private TMP_Text _optionText;
    [SerializeField] private Button _equipButton;
    [SerializeField] private TMP_Text _equipLabel;
    [SerializeField] private Button _enhanceButton;
    [SerializeField] private Button _closeButton;

    private EquipmentDetailPopupViewModel _viewModel;

    protected override bool OnCreate()
    {
        bool hasAllReferences = true;

        hasAllReferences &= UnityUtility.CheckReference(_itemView, nameof(_itemView), this);
        hasAllReferences &= UnityUtility.CheckReference(_nameText, nameof(_nameText), this);
        hasAllReferences &= UnityUtility.CheckReference(_gradeText, nameof(_gradeText), this);
        hasAllReferences &= UnityUtility.CheckReference(_levelText, nameof(_levelText), this);
        hasAllReferences &= UnityUtility.CheckReference(_expText, nameof(_expText), this);
        hasAllReferences &= UnityUtility.CheckReference(_optionText, nameof(_optionText), this);
        hasAllReferences &= UnityUtility.CheckReference(_equipButton, nameof(_equipButton), this);
        hasAllReferences &= UnityUtility.CheckReference(_equipLabel, nameof(_equipLabel), this);
        hasAllReferences &= UnityUtility.CheckReference(_enhanceButton, nameof(_enhanceButton), this);
        hasAllReferences &= UnityUtility.CheckReference(_closeButton, nameof(_closeButton), this);

        if (!hasAllReferences) { return false; }

        _equipButton.onClick.AddListener(OnEquipClicked);
        _enhanceButton.onClick.AddListener(OnEnhanceClicked);
        _closeButton.onClick.AddListener(Hide);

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
        if (_equipButton != null)
        {
            _equipButton.onClick.RemoveListener(OnEquipClicked);
        }

        if (_enhanceButton != null)
        {
            _enhanceButton.onClick.RemoveListener(OnEnhanceClicked);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Hide);
        }

        ReleaseViewModel();
    }

    public void Setup(EquipmentItem item)
    {
        ReleaseViewModel();

        if (item == null || item.Data == null)
        {
            Hide();
            return;
        }

        _viewModel = new EquipmentDetailPopupViewModel(item);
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
        if (e.PropertyName == nameof(EquipmentDetailPopupViewModel.Item))
        {
            RefreshAll();
        }
    }

    private void RefreshAll()
    {
        if (!_viewModel.IsOwned)
        {
            Hide();
            return;
        }

        _itemView.Bind(_viewModel.Item, _viewModel.IsEquipped(_viewModel.Item), false);

        _nameText.text = _viewModel.NameText;
        _nameText.color = _viewModel.GradeColor;
        _gradeText.text = _viewModel.GradeText;
        _gradeText.color = _viewModel.GradeColor;
        _levelText.text = _viewModel.LevelText;
        _expText.text = _viewModel.ExpText;
        _expText.gameObject.SetActive(!_viewModel.IsMaxLevel);
        _optionText.text = _viewModel.OptionText;

        _equipButton.interactable = !_viewModel.IsItemEquipped;
        _equipLabel.text = _viewModel.EquipButtonText;
        _enhanceButton.interactable = _viewModel.CanEnhance;
    }

    private void OnEquipClicked()
    {
        if (_viewModel == null) { return; }

        _viewModel.Equip();
    }

    private void OnEnhanceClicked()
    {
        if (_viewModel == null) { return; }

        ShowEnhanceAsync(_viewModel.Item).Forget();
    }

    private static async UniTaskVoid ShowEnhanceAsync(EquipmentItem item)
    {
        UIManager uiManager = UIManager.Instance;

        if (uiManager == null) { return; }

        EquipmentEnhancePopup popup = await uiManager.ShowAsync<EquipmentEnhancePopup>();

        if (popup == null) { return; }

        popup.Setup(item);
    }
}
