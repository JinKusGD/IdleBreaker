using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class ShopButtonView : MonoBehaviour
{
    private const string NotReadyMessage = "상점은 현재 준비 중입니다.";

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
        SystemMessagePopup.ShowMessageAsync(NotReadyMessage).Forget();
    }
}
