using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonClickSfx : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Button _button;
    [SerializeField] private string _sfxId = SfxIds.Button;

    private void Reset()
    {
        _button = GetComponent<Button>();
    }

    private void Awake()
    {
        if (_button == null)
        {
            _button = GetComponent<Button>();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) { return; }

        if (_button == null || !_button.IsInteractable()) { return; }

        AudioManager audioManager = AudioManager.Instance;

        if (audioManager == null) { return; }

        audioManager.PlayUiSfx(_sfxId);
    }
}
