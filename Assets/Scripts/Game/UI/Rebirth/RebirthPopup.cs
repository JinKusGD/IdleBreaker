using System.ComponentModel;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RebirthPopup : UIView
{
    [SerializeField] private TMP_Text _rebirthCountText;
    [SerializeField] private TMP_Text _pointsText;
    [SerializeField] private TMP_Text _earnedGoldText;
    [SerializeField] private TMP_Text _pendingPointsText;
    [SerializeField] private Button _rebirthButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private RebirthAbilityItemView[] _abilityItems;

    private RebirthPopupViewModel _viewModel;

    protected override bool OnCreate()
    {
        bool hasAllReferences = true;

        hasAllReferences &= UnityUtility.CheckReference(_rebirthCountText, nameof(_rebirthCountText), this);
        hasAllReferences &= UnityUtility.CheckReference(_pointsText, nameof(_pointsText), this);
        hasAllReferences &= UnityUtility.CheckReference(_earnedGoldText, nameof(_earnedGoldText), this);
        hasAllReferences &= UnityUtility.CheckReference(_pendingPointsText, nameof(_pendingPointsText), this);
        hasAllReferences &= UnityUtility.CheckReference(_rebirthButton, nameof(_rebirthButton), this);
        hasAllReferences &= UnityUtility.CheckReference(_closeButton, nameof(_closeButton), this);
        hasAllReferences &= HasAllAbilityItems();

        if (!hasAllReferences) { return false; }

        _rebirthButton.onClick.AddListener(OnRebirthClicked);
        _closeButton.onClick.AddListener(Hide);

        return true;
    }

    protected override void OnShow()
    {
        BindViewModel();
        BindAbilityItems();
        RefreshAll();
    }

    protected override void OnHide()
    {
        UnbindAbilityItems();
        ReleaseViewModel();
    }

    private void OnDestroy()
    {
        if (_rebirthButton != null)
        {
            _rebirthButton.onClick.RemoveListener(OnRebirthClicked);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Hide);
        }

        ReleaseViewModel();
    }

    private void BindViewModel()
    {
        ReleaseViewModel();

        _viewModel = new RebirthPopupViewModel();
        _viewModel.PropertyChanged += OnPropertyChanged;
    }

    private void ReleaseViewModel()
    {
        if (_viewModel == null) { return; }

        _viewModel.PropertyChanged -= OnPropertyChanged;
        _viewModel.Dispose();
        _viewModel = null;
    }

    private void BindAbilityItems()
    {
        int abilityCount = _viewModel.AbilityCount;

        if (abilityCount > _abilityItems.Length)
        {
            DebugUtility.LogWarning($"{nameof(RebirthPopup)}: 능력 {abilityCount}개 중 {_abilityItems.Length}개만 표시됩니다. 항목을 추가하세요.", this);
        }

        for (int i = 0; i < _abilityItems.Length; i++)
        {
            RebirthAbilityItemView item = _abilityItems[i];
            bool hasAbility = i < abilityCount;

            item.gameObject.SetActive(hasAbility);

            if (hasAbility)
            {
                item.Bind(i);
            }
        }
    }

    private void UnbindAbilityItems()
    {
        for (int i = 0; i < _abilityItems.Length; i++)
        {
            if (_abilityItems[i] != null)
            {
                _abilityItems[i].Unbind();
            }
        }
    }

    private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(RebirthPopupViewModel.RebirthCountText):
                _rebirthCountText.text = _viewModel.RebirthCountText;
                break;
            case nameof(RebirthPopupViewModel.PointsText):
                _pointsText.text = _viewModel.PointsText;
                break;
            case nameof(RebirthPopupViewModel.EarnedGoldText):
                _earnedGoldText.text = _viewModel.EarnedGoldText;
                break;
            case nameof(RebirthPopupViewModel.PendingPointsText):
                _pendingPointsText.text = _viewModel.PendingPointsText;
                break;
            case nameof(RebirthPopupViewModel.CanRebirth):
                _rebirthButton.interactable = _viewModel.CanRebirth;
                break;
        }
    }

    private void RefreshAll()
    {
        _rebirthCountText.text = _viewModel.RebirthCountText;
        _pointsText.text = _viewModel.PointsText;
        _earnedGoldText.text = _viewModel.EarnedGoldText;
        _pendingPointsText.text = _viewModel.PendingPointsText;
        _rebirthButton.interactable = _viewModel.CanRebirth;
    }

    private void OnRebirthClicked()
    {
        ShowConfirmAsync().Forget();
    }

    private static async UniTaskVoid ShowConfirmAsync()
    {
        UIManager uiManager = UIManager.Instance;

        if (uiManager == null) { return; }

        await uiManager.ShowAsync<RebirthConfirmPopup>();
    }

    private bool HasAllAbilityItems()
    {
        if (_abilityItems == null || _abilityItems.Length == 0)
        {
            DebugUtility.LogError($"{nameof(RebirthPopup)}: {nameof(_abilityItems)} is not assigned.", this);
            return false;
        }

        bool hasAllReferences = true;

        for (int i = 0; i < _abilityItems.Length; i++)
        {
            hasAllReferences &= UnityUtility.CheckReference(_abilityItems[i], $"{nameof(_abilityItems)}[{i}]", this);
        }

        return hasAllReferences;
    }
}
