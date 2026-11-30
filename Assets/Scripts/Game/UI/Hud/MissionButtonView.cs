using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class MissionButtonView : MonoBehaviour
{
    [SerializeField] private Button _button;

    private void Awake()
    {
        if (!UnityUtility.CheckReference(_button, nameof(_button), this))
        {
            enabled = false;
            return;
        }

        _button.onClick.AddListener(OnClicked);
    }

    private void OnDestroy()
    {
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnClicked);
        }
    }

    private void OnClicked()
    {
        ShowPopupAsync().Forget();
    }

    private static async UniTaskVoid ShowPopupAsync()
    {
        UIManager uiManager = UIManager.Instance;

        if (uiManager == null) { return; }

        await uiManager.ShowAsync<MissionRewardPopup>();
    }
}
