using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillChoiceView : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private Image _icon;
    [SerializeField] private TMP_Text _nameText;

    private string _skillId;

    public event Action<string> Clicked;

    private void Awake()
    {
        bool hasAllReferences = true;

        hasAllReferences &= UnityUtility.CheckReference(_button, nameof(_button), this);
        hasAllReferences &= UnityUtility.CheckReference(_icon, nameof(_icon), this);
        hasAllReferences &= UnityUtility.CheckReference(_nameText, nameof(_nameText), this);

        if (!hasAllReferences) { return; }

        _button.onClick.AddListener(OnClicked);
    }

    private void OnDestroy()
    {
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnClicked);
        }
    }

    public void Show(string skillId, Sprite icon, string displayName)
    {
        _skillId = skillId;

        if (_icon != null)
        {
            _icon.sprite = icon;
            _icon.enabled = icon != null;
        }

        if (_nameText != null)
        {
            _nameText.text = displayName;
        }

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        _skillId = null;
        gameObject.SetActive(false);
    }

    private void OnClicked()
    {
        if (string.IsNullOrEmpty(_skillId)) { return; }

        Clicked?.Invoke(_skillId);
    }
}
