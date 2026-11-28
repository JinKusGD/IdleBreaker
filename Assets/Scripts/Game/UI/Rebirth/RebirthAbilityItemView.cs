using System.ComponentModel;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RebirthAbilityItemView : MonoBehaviour
{
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _effectText;
    [SerializeField] private TMP_Text _levelText;
    [SerializeField] private TMP_Text _costText;
    [SerializeField] private Button _upgradeButton;
    [SerializeField] private GameObject _lockOverlay;
    [SerializeField] private TMP_Text _lockText;

    private RebirthAbilityItemViewModel _viewModel;
    private bool _hasAllReferences;

    private void Awake()
    {
        bool hasAllReferences = true;

        hasAllReferences &= UnityUtility.CheckReference(_nameText, nameof(_nameText), this);
        hasAllReferences &= UnityUtility.CheckReference(_effectText, nameof(_effectText), this);
        hasAllReferences &= UnityUtility.CheckReference(_levelText, nameof(_levelText), this);
        hasAllReferences &= UnityUtility.CheckReference(_costText, nameof(_costText), this);
        hasAllReferences &= UnityUtility.CheckReference(_upgradeButton, nameof(_upgradeButton), this);
        hasAllReferences &= UnityUtility.CheckReference(_lockOverlay, nameof(_lockOverlay), this);
        hasAllReferences &= UnityUtility.CheckReference(_lockText, nameof(_lockText), this);

        _hasAllReferences = hasAllReferences;

        if (!hasAllReferences) { return; }

        _upgradeButton.onClick.AddListener(OnUpgradeClicked);
    }

    private void OnDestroy()
    {
        if (_upgradeButton != null)
        {
            _upgradeButton.onClick.RemoveListener(OnUpgradeClicked);
        }

        Unbind();
    }

    public void Bind(int abilityIndex)
    {
        if (!_hasAllReferences) { return; }

        Unbind();

        _viewModel = new RebirthAbilityItemViewModel(abilityIndex);
        _viewModel.PropertyChanged += OnPropertyChanged;

        RefreshAll();
    }

    public void Unbind()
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
            case nameof(RebirthAbilityItemViewModel.IsUnlocked):
                RefreshState();
                break;
            case nameof(RebirthAbilityItemViewModel.Level):
                RefreshProgress();
                break;
            case nameof(RebirthAbilityItemViewModel.CanUpgrade):
                RefreshCanUpgrade();
                break;
        }
    }

    private void OnUpgradeClicked()
    {
        if (_viewModel == null) { return; }

        _viewModel.Upgrade();
    }

    private void RefreshAll()
    {
        _nameText.text = _viewModel.Name;
        RefreshState();
    }

    private void RefreshState()
    {
        RefreshLock();
        RefreshProgress();
        RefreshCanUpgrade();
    }

    private void RefreshLock()
    {
        bool isUnlocked = _viewModel.IsUnlocked;

        _lockOverlay.SetActive(!isUnlocked);
        _lockText.text = _viewModel.LockText;
        _upgradeButton.gameObject.SetActive(isUnlocked);
    }

    private void RefreshProgress()
    {
        _levelText.text = _viewModel.LevelText;
        _effectText.text = _viewModel.EffectText;
        _costText.text = _viewModel.CostText;
    }

    private void RefreshCanUpgrade()
    {
        _upgradeButton.interactable = _viewModel.CanUpgrade;
    }
}
