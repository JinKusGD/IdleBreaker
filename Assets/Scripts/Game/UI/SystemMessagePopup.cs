using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

public class SystemMessagePopup : UIView
{
    [SerializeField] private TMP_Text _messageText;
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private float _displaySeconds = 1.2f;
    [SerializeField] private float _fadeSeconds = 0.3f;

    private float _elapsed;

    public static async UniTask ShowMessageAsync(string message)
    {
        UIManager uiManager = UIManager.Instance;

        if (uiManager == null) { return; }

        SystemMessagePopup popup = await uiManager.ShowAsync<SystemMessagePopup>();

        if (popup == null) { return; }

        popup.SetMessage(message);
    }

    protected override bool OnCreate()
    {
        bool hasAllReferences = true;

        hasAllReferences &= UnityUtility.CheckReference(_messageText, nameof(_messageText), this);
        hasAllReferences &= UnityUtility.CheckReference(_canvasGroup, nameof(_canvasGroup), this);

        if (!hasAllReferences) { return false; }

        _canvasGroup.blocksRaycasts = false;
        _canvasGroup.interactable = false;

        return true;
    }

    protected override void OnShow()
    {
        ResetTimer();
    }

    public void SetMessage(string message)
    {
        _messageText.text = message;
        ResetTimer();
    }

    private void ResetTimer()
    {
        _elapsed = 0f;
        _canvasGroup.alpha = 1f;
    }

    private void Update()
    {
        _elapsed += Time.unscaledDeltaTime;

        if (_elapsed < _displaySeconds) { return; }

        float fadeProgress = (_elapsed - _displaySeconds) / Mathf.Max(0.01f, _fadeSeconds);

        if (fadeProgress >= 1f)
        {
            Hide();
            return;
        }

        _canvasGroup.alpha = 1f - fadeProgress;
    }
}
