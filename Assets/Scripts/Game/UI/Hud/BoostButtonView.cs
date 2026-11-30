using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoostButtonView : MonoBehaviour
{
    private const float NormalTimeScale = 1f;
    private const float BoostTimeScale = 2f;

    [SerializeField] private Button _button;
    [SerializeField] private Image _background;
    [SerializeField] private TMP_Text _label;

    [SerializeField] private Color _onColor = new Color(1f, 0.8f, 0.28f, 1f);
    [SerializeField] private Color _offColor = new Color(0.62f, 0.62f, 0.62f, 1f);
    [SerializeField] private Color _onLabelColor = Color.white;
    [SerializeField] private Color _offLabelColor = new Color(0.85f, 0.85f, 0.85f, 1f);

    private bool _isBoosted;

    private void Awake()
    {
        bool hasAllReferences = true;

        hasAllReferences &= UnityUtility.CheckReference(_button, nameof(_button), this);
        hasAllReferences &= UnityUtility.CheckReference(_background, nameof(_background), this);
        hasAllReferences &= UnityUtility.CheckReference(_label, nameof(_label), this);

        if (!hasAllReferences)
        {
            enabled = false;
            return;
        }

        _button.onClick.AddListener(OnClicked);
        SetBoost(false);
    }

    private void OnDestroy()
    {
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnClicked);
        }

        Time.timeScale = NormalTimeScale;
    }

    private void OnClicked()
    {
        SetBoost(!_isBoosted);
    }

    private void SetBoost(bool isBoosted)
    {
        _isBoosted = isBoosted;

        if (isBoosted)
        {
            Time.timeScale = BoostTimeScale;
        }
        else
        {
            Time.timeScale = NormalTimeScale;
        }

        RefreshVisual();
    }

    private void RefreshVisual()
    {
        if (_isBoosted)
        {
            _background.color = _onColor;
            _label.color = _onLabelColor;
        }
        else
        {
            _background.color = _offColor;
            _label.color = _offLabelColor;
        }
    }
}
