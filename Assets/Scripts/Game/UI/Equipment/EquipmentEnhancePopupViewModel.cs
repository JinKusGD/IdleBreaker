using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class EquipmentEnhancePopupViewModel : INotifyPropertyChanged, IDisposable, IEquipmentItemState
{
    private static readonly PropertyChangedEventArgs CandidatesChangedArgs = new PropertyChangedEventArgs(nameof(Candidates));
    private static readonly PropertyChangedEventArgs PreviewChangedArgs = new PropertyChangedEventArgs(nameof(SelectedExp));

    private const string Arrow = " → ";
    private const string GainedExpFormat = "획득 경험치 +{0}";
    private const string MaxLevelText = "최대 레벨";
    private const string ExpSeparator = "  |  ";
    private const string NoMaterialText = "재료로 쓸 수 있는 장비가 없습니다.";
    private const string MaxLevelEmptyText = "최대 레벨이라 더 강화할 수 없습니다.";

    private readonly List<EquipmentItem> _candidates = new List<EquipmentItem>();
    private readonly List<EquipmentItem> _selected = new List<EquipmentItem>();
    private readonly List<EquipmentItem> _materialBuffer = new List<EquipmentItem>();
    private readonly EquipmentItemComparer _comparer;

    private EquipmentModel _model;
    private int _previewLevel;
    private int _previewExp;

    public event PropertyChangedEventHandler PropertyChanged;

    public EquipmentItem Target { get; }

    public IReadOnlyList<EquipmentItem> Candidates
    {
        get
        {
            if (IsTargetMaxLevel)
            {
                return Array.Empty<EquipmentItem>();
            }

            return _candidates;
        }
    }

    public string NameText
    {
        get { return Target.Data.Name; }
    }

    public Color GradeColor
    {
        get { return EquipmentDisplay.GetGradeColor(Target.Data.Grade); }
    }

    public string LevelText
    {
        get
        {
            string current = EquipmentDisplay.GetLevelText(Target.Level, IsTargetMaxLevel);

            if (!HasPreview)
            {
                return current;
            }

            return EquipmentDisplay.GetShortLevelText(Target.Level) + Arrow + EquipmentDisplay.GetLevelText(_previewLevel, EquipmentService.IsMaxLevel(_previewLevel));
        }
    }

    public string OptionText
    {
        get
        {
            string current = EquipmentDisplay.GetOptionText(Target.Data.Slot, EquipmentService.GetValue(Target));

            if (!HasPreview)
            {
                return current;
            }

            return current + Arrow + NumberUtility.FormatPercent(EquipmentService.GetValue(Target.Data, _previewLevel));
        }
    }

    public string ExpText
    {
        get
        {
            if (IsTargetMaxLevel)
            {
                return MaxLevelText;
            }

            string gained = string.Format(GainedExpFormat, SelectedExp);

            if (EquipmentService.IsMaxLevel(_previewLevel))
            {
                return gained + " (" + MaxLevelText + ")";
            }

            return gained + ExpSeparator + EquipmentDisplay.GetExpText(_previewExp, EquipmentService.GetRequiredExp(_previewLevel));
        }
    }

    public string EmptyText
    {
        get
        {
            if (IsTargetMaxLevel)
            {
                return MaxLevelEmptyText;
            }

            if (_candidates.Count == 0)
            {
                return NoMaterialText;
            }

            return string.Empty;
        }
    }

    public int SelectedExp
    {
        get { return EquipmentService.GetTotalMaterialExp(_selected); }
    }

    public bool CanEnhance
    {
        get { return EquipmentService.CanEnhance(Target, _selected); }
    }

    public bool IsTargetMaxLevel
    {
        get { return EquipmentService.IsMaxLevel(Target.Level); }
    }

    public bool IsOwned
    {
        get { return _model != null && _model.Contains(Target); }
    }

    private bool HasPreview
    {
        get { return _previewLevel != Target.Level; }
    }

    public EquipmentEnhancePopupViewModel(EquipmentItem target)
    {
        Target = target;
        _model = ModelManager.Instance.EquipmentModel;
        _comparer = new EquipmentItemComparer(_model);
        _model.PropertyChanged += OnModelPropertyChanged;

        RebuildCandidates();
        UpdatePreview();
    }

    public void Dispose()
    {
        if (_model != null)
        {
            _model.PropertyChanged -= OnModelPropertyChanged;
            _model = null;
        }

        PropertyChanged = null;
    }

    public void Toggle(EquipmentItem item)
    {
        if (_selected.Remove(item))
        {
            UpdatePreview();
            PropertyChanged?.Invoke(this, PreviewChangedArgs);
            return;
        }

        if (EquipmentService.IsMaxLevel(_previewLevel)) { return; }

        if (!EquipmentService.CanUseAsMaterial(Target, item)) { return; }

        _selected.Add(item);
        UpdatePreview();
        PropertyChanged?.Invoke(this, PreviewChangedArgs);
    }

    public bool Enhance()
    {
        _materialBuffer.Clear();
        _materialBuffer.AddRange(_selected);
        _selected.Clear();

        if (!EquipmentService.TryEnhance(Target, _materialBuffer))
        {
            _selected.AddRange(_materialBuffer);
            _materialBuffer.Clear();
            return false;
        }

        _materialBuffer.Clear();
        return true;
    }

    public bool IsEquipped(EquipmentItem item)
    {
        return _model != null && _model.IsEquipped(item);
    }

    public bool IsSelected(EquipmentItem item)
    {
        return _selected.Contains(item);
    }

    private void RebuildCandidates()
    {
        EquipmentService.GetMaterialCandidates(Target, _candidates);
        _candidates.Sort(_comparer);

        for (int i = _selected.Count - 1; i >= 0; i--)
        {
            if (!_candidates.Contains(_selected[i]))
            {
                _selected.RemoveAt(i);
            }
        }
    }

    private void UpdatePreview()
    {
        EquipmentService.PreviewEnhance(Target, SelectedExp, out _previewLevel, out _previewExp);
    }

    private void OnModelPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(EquipmentModel.Items):
            case nameof(EquipmentModel.Equipped):
                RebuildCandidates();
                UpdatePreview();
                PropertyChanged?.Invoke(this, CandidatesChangedArgs);
                PropertyChanged?.Invoke(this, PreviewChangedArgs);
                break;
        }
    }
}
