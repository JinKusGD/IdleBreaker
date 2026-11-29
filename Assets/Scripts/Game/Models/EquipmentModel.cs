using System;
using System.Collections.Generic;
using System.ComponentModel;

public class EquipmentModel : ObservableModel
{
    private const string Tag = "EquipmentModel";

    private static readonly PropertyChangedEventArgs ItemsChangedArgs = new PropertyChangedEventArgs(nameof(Items));
    private static readonly PropertyChangedEventArgs EquippedChangedArgs = new PropertyChangedEventArgs(nameof(Equipped));

    private readonly List<EquipmentItem> _items = new List<EquipmentItem>();
    private readonly Dictionary<EquipmentSlot, EquipmentItem> _equipped = new Dictionary<EquipmentSlot, EquipmentItem>();

    private int _nextUid = 1;

    public IReadOnlyList<EquipmentItem> Items
    {
        get { return _items; }
    }

    public IReadOnlyDictionary<EquipmentSlot, EquipmentItem> Equipped
    {
        get { return _equipped; }
    }

    public bool Contains(EquipmentItem item)
    {
        return item != null && _items.Contains(item);
    }

    public EquipmentItem GetEquipped(EquipmentSlot slot)
    {
        _equipped.TryGetValue(slot, out EquipmentItem item);
        return item;
    }

    public bool IsEquipped(EquipmentItem item)
    {
        if (item == null || item.Data == null) { return false; }

        return GetEquipped(item.Data.Slot) == item;
    }

    public void AddItems(List<EquipmentData> dataList, List<EquipmentItem> results)
    {
        results.Clear();

        foreach (EquipmentData data in dataList)
        {
            if (data == null) { continue; }

            EquipmentItem item = new EquipmentItem(_nextUid, data, EquipmentItem.MinLevel, 0);

            _nextUid++;
            _items.Add(item);
            results.Add(item);
        }

        if (results.Count > 0)
        {
            RaisePropertyChanged(ItemsChangedArgs);
        }
    }

    public void RemoveItems(List<EquipmentItem> items)
    {
        bool isRemoved = false;

        foreach (EquipmentItem item in items)
        {
            if (IsEquipped(item)) { continue; }

            isRemoved |= _items.Remove(item);
        }

        if (isRemoved)
        {
            RaisePropertyChanged(ItemsChangedArgs);
        }
    }

    public void SetProgress(EquipmentItem item, int level, int exp)
    {
        if (!Contains(item)) { return; }

        item.SetProgress(level, exp);
        RaisePropertyChanged(ItemsChangedArgs);
    }

    public bool Equip(EquipmentItem item)
    {
        if (!Contains(item) || IsEquipped(item)) { return false; }

        _equipped[item.Data.Slot] = item;
        RaisePropertyChanged(EquippedChangedArgs);
        return true;
    }

    public void Load(EquipmentSaveData data)
    {
        data ??= new EquipmentSaveData();

        _items.Clear();
        _equipped.Clear();

        LoadItems(data.Items);
        LoadEquipped(data.EquippedUids);

        _nextUid = Math.Max(data.NextUid, GetMaxUid() + 1);

        RaisePropertyChanged(ItemsChangedArgs);
        RaisePropertyChanged(EquippedChangedArgs);
    }

    public EquipmentSaveData CreateSaveData()
    {
        EquipmentSaveData data = new EquipmentSaveData();

        data.NextUid = _nextUid;

        foreach (EquipmentItem item in _items)
        {
            EquipmentItemSaveData itemData = new EquipmentItemSaveData();

            itemData.Uid = item.Uid;
            itemData.Id = item.Data.Id;
            itemData.Level = item.Level;
            itemData.Exp = item.Exp;

            data.Items.Add(itemData);
        }

        foreach (EquipmentItem item in _equipped.Values)
        {
            data.EquippedUids.Add(item.Uid);
        }

        return data;
    }

    private void LoadItems(List<EquipmentItemSaveData> items)
    {
        if (items == null) { return; }

        EquipmentTable table = DataManager.Instance.Equipments;
        int maxLevel = DataManager.Instance.Config.Equipment.MaxLevel;
        HashSet<int> uids = new HashSet<int>();

        foreach (EquipmentItemSaveData itemData in items)
        {
            if (itemData == null) { continue; }

            if (!uids.Add(itemData.Uid))
            {
                DebugUtility.LogWarning($"[{Tag}] 저장된 장비 Uid {itemData.Uid}('{itemData.Id}')가 중복되어 제외합니다.");
                continue;
            }

            if (!table.TryGetById(itemData.Id, out EquipmentData data))
            {
                DebugUtility.LogWarning($"[{Tag}] 저장된 장비 '{itemData.Id}'가 테이블에 없어 제외합니다.");
                continue;
            }

            int level = Math.Clamp(itemData.Level, EquipmentItem.MinLevel, maxLevel);
            int exp = level >= maxLevel ? 0 : Math.Max(0, itemData.Exp);

            _items.Add(new EquipmentItem(itemData.Uid, data, level, exp));
        }
    }

    private void LoadEquipped(List<int> equippedUids)
    {
        if (equippedUids == null) { return; }

        foreach (int uid in equippedUids)
        {
            EquipmentItem item = FindItem(uid);

            if (item == null) { continue; }

            EquipmentItem previous = GetEquipped(item.Data.Slot);

            if (previous != null && previous != item)
            {
                DebugUtility.LogWarning($"[{Tag}] {item.Data.Slot} 부위에 장착 장비가 여러 개라 Uid {item.Uid}만 장착합니다. (제외: Uid {previous.Uid})");
            }

            _equipped[item.Data.Slot] = item;
        }
    }

    private EquipmentItem FindItem(int uid)
    {
        foreach (EquipmentItem item in _items)
        {
            if (item.Uid == uid)
            {
                return item;
            }
        }

        return null;
    }

    private int GetMaxUid()
    {
        int maxUid = 0;

        foreach (EquipmentItem item in _items)
        {
            maxUid = Math.Max(maxUid, item.Uid);
        }

        return maxUid;
    }
}
