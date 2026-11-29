using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class EquipmentDetailPopupViewModel : INotifyPropertyChanged, IDisposable, IEquipmentItemState
{
    private static readonly PropertyChangedEventArgs ItemChangedArgs = new PropertyChangedEventArgs(nameof(Item));

    private const string EquipText = "장착";
    private const string EquippedText = "장착 중";

    private static readonly List<EquipmentItem> CandidateBuffer = new List<EquipmentItem>();

    private EquipmentModel _model;

    public event PropertyChangedEventHandler PropertyChanged;

    public EquipmentItem Item { get; }

    public string NameText
    {
        get { return Item.Data.Name; }
    }

    public string GradeText
    {
        get { return EquipmentDisplay.GetGradeName(Item.Data.Grade); }
    }

    public Color GradeColor
    {
        get { return EquipmentDisplay.GetGradeColor(Item.Data.Grade); }
    }

    public bool IsMaxLevel
    {
        get { return EquipmentService.IsMaxLevel(Item.Level); }
    }

    public string LevelText
    {
        get { return EquipmentDisplay.GetLevelText(Item.Level, IsMaxLevel); }
    }

    public string ExpText
    {
        get
        {
            if (IsMaxLevel)
            {
                return string.Empty;
            }

            return EquipmentDisplay.GetExpText(Item.Exp, EquipmentService.GetRequiredExp(Item.Level));
        }
    }

    public string OptionText
    {
        get { return EquipmentDisplay.GetOptionText(Item.Data.Slot, EquipmentService.GetValue(Item)); }
    }

    public bool IsOwned
    {
        get { return _model != null && _model.Contains(Item); }
    }

    public bool IsItemEquipped
    {
        get { return IsEquipped(Item); }
    }

    public string EquipButtonText
    {
        get { return IsItemEquipped ? EquippedText : EquipText; }
    }

    public bool CanEnhance
    {
        get
        {
            if (IsMaxLevel) { return false; }

            EquipmentService.GetMaterialCandidates(Item, CandidateBuffer);

            bool hasCandidate = CandidateBuffer.Count > 0;

            CandidateBuffer.Clear();

            return hasCandidate;
        }
    }

    public EquipmentDetailPopupViewModel(EquipmentItem item)
    {
        Item = item;
        _model = ModelManager.Instance.EquipmentModel;
        _model.PropertyChanged += OnModelPropertyChanged;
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

    public void Equip()
    {
        EquipmentService.TryEquip(Item);
    }

    public bool IsEquipped(EquipmentItem item)
    {
        return _model != null && _model.IsEquipped(item);
    }

    public bool IsSelected(EquipmentItem item)
    {
        return false;
    }

    private void OnModelPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(EquipmentModel.Items):
            case nameof(EquipmentModel.Equipped):
                PropertyChanged?.Invoke(this, ItemChangedArgs);
                break;
        }
    }
}
