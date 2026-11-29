using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DimedCloser : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Button _targetButton;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) { return; }

        if (_targetButton == null || !_targetButton.IsInteractable()) { return; }

        _targetButton.onClick.Invoke();
    }
}
