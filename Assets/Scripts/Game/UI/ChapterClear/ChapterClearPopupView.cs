using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChapterClearPopupView : UIView
{
    private const float AutoCloseSeconds = 5f;

    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private TMP_Text _messageText;
    [SerializeField] private TMP_Text _confirmText;
    [SerializeField] private Button _confirmButton;

    private ChapterClearPopupViewModel _viewModel;
    private bool _isClosed;
    private int _shownSeconds;

    public async UniTask WaitForCloseAsync(CancellationToken token)
    {
        float remaining = AutoCloseSeconds;

        while (!_isClosed && remaining > 0f)
        {
            RefreshConfirmText(remaining);

            await UniTask.Yield(PlayerLoopTiming.Update, token);

            remaining -= Time.unscaledDeltaTime;
        }

        _isClosed = true;
        Hide();
    }

    protected override bool OnCreate()
    {
        bool hasAllReferences = true;

        hasAllReferences &= UnityUtility.CheckReference(_titleText, nameof(_titleText), this);
        hasAllReferences &= UnityUtility.CheckReference(_messageText, nameof(_messageText), this);
        hasAllReferences &= UnityUtility.CheckReference(_confirmText, nameof(_confirmText), this);
        hasAllReferences &= UnityUtility.CheckReference(_confirmButton, nameof(_confirmButton), this);

        if (!hasAllReferences) { return false; }

        _confirmButton.onClick.AddListener(OnConfirmClicked);

        return true;
    }

    protected override void OnShow()
    {
        _isClosed = false;
        _viewModel = new ChapterClearPopupViewModel();

        _titleText.text = _viewModel.TitleText;
        _messageText.text = _viewModel.MessageText;
        _shownSeconds = 0;

        RefreshConfirmText(AutoCloseSeconds);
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

    private void RefreshConfirmText(float remaining)
    {
        if (_viewModel == null) { return; }

        int seconds = Mathf.CeilToInt(remaining);

        if (seconds == _shownSeconds) { return; }

        _shownSeconds = seconds;
        _confirmText.text = _viewModel.GetConfirmText(seconds);
    }

    private void OnConfirmClicked()
    {
        _isClosed = true;
    }
}
