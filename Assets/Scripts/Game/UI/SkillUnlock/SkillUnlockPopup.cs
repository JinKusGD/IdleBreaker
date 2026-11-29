using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillUnlockPopup : UIView
{
    [SerializeField] private TMP_Text _messageText;
    [SerializeField] private SkillChoiceView[] _choices;
    [SerializeField] private Button _closeButton;

    private SkillUnlockPopupViewModel _viewModel;

    protected override bool OnCreate()
    {
        bool hasAllReferences = true;

        hasAllReferences &= UnityUtility.CheckReference(_messageText, nameof(_messageText), this);
        hasAllReferences &= UnityUtility.CheckReference(_closeButton, nameof(_closeButton), this);
        hasAllReferences &= HasAllChoices();

        if (!hasAllReferences) { return false; }

        _viewModel = new SkillUnlockPopupViewModel();
        _closeButton.onClick.AddListener(Hide);

        foreach (SkillChoiceView choice in _choices)
        {
            choice.Clicked += OnChoiceClicked;
        }

        return true;
    }

    protected override void OnShow()
    {
        Refresh();
    }

    private void OnDestroy()
    {
        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Hide);
        }

        if (_choices == null) { return; }

        foreach (SkillChoiceView choice in _choices)
        {
            if (choice != null)
            {
                choice.Clicked -= OnChoiceClicked;
            }
        }
    }

    private void Refresh()
    {
        IReadOnlyList<string> candidates = _viewModel.Candidates;

        if (candidates.Count == 0)
        {
            Hide();
            return;
        }

        _messageText.text = _viewModel.MessageText;

        for (int i = 0; i < _choices.Length; i++)
        {
            if (i >= candidates.Count)
            {
                _choices[i].Hide();
                continue;
            }

            string skillId = candidates[i];
            _choices[i].Show(skillId, _viewModel.GetIcon(skillId), _viewModel.GetName(skillId));
        }
    }

    private void OnChoiceClicked(string skillId)
    {
        if (_viewModel.Unlock(skillId))
        {
            Hide();
            return;
        }

        Refresh();

        if (IsShown)
        {
            _messageText.text = _viewModel.FailReasonText;
        }
    }

    private bool HasAllChoices()
    {
        if (_choices == null || _choices.Length == 0)
        {
            DebugUtility.LogError($"{nameof(SkillUnlockPopup)}: {nameof(_choices)} is not assigned.", this);
            return false;
        }

        bool hasAllReferences = true;

        for (int i = 0; i < _choices.Length; i++)
        {
            hasAllReferences &= UnityUtility.CheckReference(_choices[i], $"{nameof(_choices)}[{i}]", this);
        }

        return hasAllReferences;
    }
}
