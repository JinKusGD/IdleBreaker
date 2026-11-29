using System;
using System.Collections.Generic;
using System.ComponentModel;

public class InventoryPopupViewModel : INotifyPropertyChanged, IDisposable, IEquipmentItemState
{
    private static readonly PropertyChangedEventArgs ManaStoneTextChangedArgs = new PropertyChangedEventArgs(nameof(ManaStoneText));
    private static readonly PropertyChangedEventArgs ItemsChangedArgs = new PropertyChangedEventArgs(nameof(Items));
    private static readonly PropertyChangedEventArgs FilterChangedArgs = new PropertyChangedEventArgs(nameof(Filter));
   
    private static readonly PropertyChangedEventArgs CanSingleDrawChangedArgs = new PropertyChangedEventArgs(nameof(CanSingleDraw));
    private static readonly PropertyChangedEventArgs CanTenDrawChangedArgs = new PropertyChangedEventArgs(nameof(CanTenDraw));

    private readonly List<EquipmentItem> _items = new List<EquipmentItem>();
    private readonly EquipmentItemComparer _comparer;

    private EquipmentModel _equipmentModel;
    private CurrencyModel _currencyModel;

    private EquipmentSlot? _filter;

    public event PropertyChangedEventHandler PropertyChanged;

    public string ManaStoneText
    {
        get { return NumberUtility.Format(_currencyModel.ManaStone); }
    }

    public IReadOnlyList<EquipmentItem> Items
    {
        get { return _items; }
    }

    public EquipmentSlot? Filter
    {
        get { return _filter; }
    }

    public string SingleDrawCostText
    {
        get { return EquipmentService.GetDrawCost(EquipmentService.SingleDrawCount).ToString(); }
    }

    public string TenDrawCostText
    {
        get { return EquipmentService.GetDrawCost(EquipmentService.TenDrawCount).ToString(); }
    }

    public bool CanSingleDraw
    {
        get { return EquipmentService.CanDraw(EquipmentService.SingleDrawCount); }
    }

    public bool CanTenDraw
    {
        get { return EquipmentService.CanDraw(EquipmentService.TenDrawCount); }
    }

    public InventoryPopupViewModel()
    {
        _equipmentModel = ModelManager.Instance.EquipmentModel;
        _currencyModel = ModelManager.Instance.CurrencyModel;
        _comparer = new EquipmentItemComparer(_equipmentModel);

        _equipmentModel.PropertyChanged += OnEquipmentModelPropertyChanged;
        _currencyModel.PropertyChanged += OnCurrencyModelPropertyChanged;

        RebuildItems();
    }

    public void Dispose()
    {
        if (_equipmentModel != null)
        {
            _equipmentModel.PropertyChanged -= OnEquipmentModelPropertyChanged;
            _equipmentModel = null;
        }

        if (_currencyModel != null)
        {
            _currencyModel.PropertyChanged -= OnCurrencyModelPropertyChanged;
            _currencyModel = null;
        }

        PropertyChanged = null;
    }

    public void SetFilter(EquipmentSlot? filter)
    {
        if (_filter == filter) { return; }

        _filter = filter;
        RebuildItems();

        PropertyChanged?.Invoke(this, FilterChangedArgs);
        PropertyChanged?.Invoke(this, ItemsChangedArgs);
    }

    public bool TryDraw(int count, List<EquipmentItem> results)
    {
        return EquipmentService.TryDraw(count, results);
    }

    public bool IsEquipped(EquipmentItem item)
    {
        return _equipmentModel != null && _equipmentModel.IsEquipped(item);
    }

    public bool IsSelected(EquipmentItem item)
    {
        return false;
    }

    private void RebuildItems()
    {
        _items.Clear();

        foreach (EquipmentItem item in _equipmentModel.Items)
        {
            if (!_filter.HasValue || item.Data.Slot == _filter.Value)
            {
                _items.Add(item);
            }
        }

        _items.Sort(_comparer);
    }

    private void OnEquipmentModelPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(EquipmentModel.Items):
            case nameof(EquipmentModel.Equipped):
                RebuildItems();
                PropertyChanged?.Invoke(this, ItemsChangedArgs);
                break;
        }
    }

    private void OnCurrencyModelPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(CurrencyModel.ManaStone)) { return; }

        PropertyChanged?.Invoke(this, ManaStoneTextChangedArgs);
        PropertyChanged?.Invoke(this, CanSingleDrawChangedArgs);
        PropertyChanged?.Invoke(this, CanTenDrawChangedArgs);
    }
}
