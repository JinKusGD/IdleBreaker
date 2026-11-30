using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OfflineRewardPopup : UIView
{
    [SerializeField] private TMP_Text _messageText;
    [SerializeField] private TMP_Text _goldAmountText;
    [SerializeField] private Button _confirmButton;

    private OfflineRewardPopupViewModel _viewModel;

    protected override bool OnCreate()
    {
        bool hasAllReferences = true;

        hasAllReferences &= UnityUtility.CheckReference(_messageText, nameof(_messageText), this);
        hasAllReferences &= UnityUtility.CheckReference(_goldAmountText, nameof(_goldAmountText), this);
        hasAllReferences &= UnityUtility.CheckReference(_confirmButton, nameof(_confirmButton), this);

        if (!hasAllReferences) { return false; }

        _confirmButton.onClick.AddListener(OnConfirmClicked);

        return true;
    }

    protected override void OnShow()
    {
        _viewModel = new OfflineRewardPopupViewModel();

        _messageText.text = _viewModel.MessageText;
        _goldAmountText.text = _viewModel.GoldAmountText;
    }

    protected override void OnHide()
    {
        _viewModel = null;
    }

    private void OnDestroy()
    {
        if (_confirmButton != null)
        {
            _confirmButton.onClick.RemoveListener(OnConfirmClicked);
        }
    }

    private void OnConfirmClicked()
    {
        if (_viewModel != null)
        {
            _viewModel.Claim();
        }

        Hide();
    }
}
