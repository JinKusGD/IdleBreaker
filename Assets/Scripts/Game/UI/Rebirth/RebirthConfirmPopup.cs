using System.ComponentModel;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;

public class RebirthConfirmPopup : UIView
{
    [SerializeField] private TMP_Text _messageText;
    [SerializeField] private Button _pointButton;
    [SerializeField] private TMP_Text _pointButtonText;
    [SerializeField] private Button _unlockButton;
    [SerializeField] private TMP_Text _unlockButtonText;
    [SerializeField] private Button _cancelButton;

    private RebirthConfirmPopupViewModel _viewModel;

    protected override bool OnCreate()
    {
        bool hasAllReferences = true;

        hasAllReferences &= UnityUtility.CheckReference(_messageText, nameof(_messageText), this);
        hasAllReferences &= UnityUtility.CheckReference(_pointButton, nameof(_pointButton), this);
        hasAllReferences &= UnityUtility.CheckReference(_pointButtonText, nameof(_pointButtonText), this);
        hasAllReferences &= UnityUtility.CheckReference(_unlockButton, nameof(_unlockButton), this);
        hasAllReferences &= UnityUtility.CheckReference(_unlockButtonText, nameof(_unlockButtonText), this);
        hasAllReferences &= UnityUtility.CheckReference(_cancelButton, nameof(_cancelButton), this);

        if (!hasAllReferences) { return false; }

        _pointButton.onClick.AddListener(OnPointClicked);
        _unlockButton.onClick.AddListener(OnUnlockClicked);
        _cancelButton.onClick.AddListener(Hide);

        return true;
    }

    protected override void OnShow()
    {
        BindViewModel();

        if (!_viewModel.CanRebirth)
        {
            Hide();
            return;
        }

        RefreshAll();
    }

    protected override void OnHide()
    {
        ReleaseViewModel();
    }

    private void OnDestroy()
    {
        if (_pointButton != null)
        {
            _pointButton.onClick.RemoveListener(OnPointClicked);
        }

        if (_unlockButton != null)
        {
            _unlockButton.onClick.RemoveListener(OnUnlockClicked);
        }

        if (_cancelButton != null)
        {
            _cancelButton.onClick.RemoveListener(Hide);
        }

        ReleaseViewModel();
    }

    private void BindViewModel()
    {
        ReleaseViewModel();

        _viewModel = new RebirthConfirmPopupViewModel();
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
        if (e.PropertyName == nameof(RebirthConfirmPopupViewModel.PointRewardText))
        {
            _pointButtonText.text = _viewModel.PointRewardText;
        }
    }

    private void RefreshAll()
    {
        _messageText.text = _viewModel.MessageText;
        _pointButtonText.text = _viewModel.PointRewardText;
        _unlockButtonText.text = _viewModel.UnlockRewardText;
        _unlockButton.gameObject.SetActive(_viewModel.HasLockedAbility);
    }

    private void OnPointClicked()
    {
        Rebirth(false);
    }

    private void OnUnlockClicked()
    {
        Rebirth(true);
    }

    private void Rebirth(bool unlockAbility)
    {
        RebirthConfirmPopupViewModel viewModel = _viewModel;

        if (viewModel == null) { return; }

        Hide();

        UIManager uiManager = UIManager.Instance;

        if (uiManager != null)
        {
            uiManager.Hide<RebirthPopup>();
        }

        viewModel.RebirthAsync(unlockAbility).Forget();
    }
}
