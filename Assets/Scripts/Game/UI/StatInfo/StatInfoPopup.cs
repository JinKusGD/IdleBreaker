using System.ComponentModel;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatInfoPopup : UIView
{
    [SerializeField] private TMP_Text _attackValueText;
    [SerializeField] private TMP_Text _attackDetailText;
    [SerializeField] private TMP_Text _goldValueText;
    [SerializeField] private TMP_Text _goldDetailText;
    [SerializeField] private TMP_Text _cooldownValueText;
    [SerializeField] private TMP_Text _cooldownDetailText;
    [SerializeField] private TMP_Text _costValueText;
    [SerializeField] private TMP_Text _costDetailText;
    [SerializeField] private TMP_Text _manaStoneValueText;
    [SerializeField] private TMP_Text _manaStoneDetailText;
    [SerializeField] private TMP_Text _skillSlotValueText;
    [SerializeField] private TMP_Text _skillSlotDetailText;
    [SerializeField] private Button _closeButton;

    private StatInfoPopupViewModel _viewModel;

    protected override bool OnCreate()
    {
        bool hasAllReferences = true;

        hasAllReferences &= UnityUtility.CheckReference(_attackValueText, nameof(_attackValueText), this);
        hasAllReferences &= UnityUtility.CheckReference(_attackDetailText, nameof(_attackDetailText), this);
        hasAllReferences &= UnityUtility.CheckReference(_goldValueText, nameof(_goldValueText), this);
        hasAllReferences &= UnityUtility.CheckReference(_goldDetailText, nameof(_goldDetailText), this);
        hasAllReferences &= UnityUtility.CheckReference(_cooldownValueText, nameof(_cooldownValueText), this);
        hasAllReferences &= UnityUtility.CheckReference(_cooldownDetailText, nameof(_cooldownDetailText), this);
        hasAllReferences &= UnityUtility.CheckReference(_costValueText, nameof(_costValueText), this);
        hasAllReferences &= UnityUtility.CheckReference(_costDetailText, nameof(_costDetailText), this);
        hasAllReferences &= UnityUtility.CheckReference(_manaStoneValueText, nameof(_manaStoneValueText), this);
        hasAllReferences &= UnityUtility.CheckReference(_manaStoneDetailText, nameof(_manaStoneDetailText), this);
        hasAllReferences &= UnityUtility.CheckReference(_skillSlotValueText, nameof(_skillSlotValueText), this);
        hasAllReferences &= UnityUtility.CheckReference(_skillSlotDetailText, nameof(_skillSlotDetailText), this);
        hasAllReferences &= UnityUtility.CheckReference(_closeButton, nameof(_closeButton), this);

        if (!hasAllReferences) { return false; }

        _closeButton.onClick.AddListener(Hide);

        return true;
    }

    protected override void OnShow()
    {
        BindViewModel();
        Refresh();
    }

    protected override void OnHide()
    {
        ReleaseViewModel();
    }

    private void OnDestroy()
    {
        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Hide);
        }

        ReleaseViewModel();
    }

    private void BindViewModel()
    {
        ReleaseViewModel();

        _viewModel = new StatInfoPopupViewModel();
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
        Refresh();
    }

    private void Refresh()
    {
        if (_viewModel == null) { return; }

        _attackValueText.text = _viewModel.AttackValueText;
        _attackDetailText.text = _viewModel.AttackDetailText;
        _goldValueText.text = _viewModel.GoldValueText;
        _goldDetailText.text = _viewModel.GoldDetailText;
        _cooldownValueText.text = _viewModel.CooldownValueText;
        _cooldownDetailText.text = _viewModel.CooldownDetailText;
        _costValueText.text = _viewModel.CostValueText;
        _costDetailText.text = _viewModel.CostDetailText;
        _manaStoneValueText.text = _viewModel.ManaStoneValueText;
        _manaStoneDetailText.text = _viewModel.ManaStoneDetailText;
        _skillSlotValueText.text = _viewModel.SkillSlotValueText;
        _skillSlotDetailText.text = _viewModel.SkillSlotDetailText;
    }
}
