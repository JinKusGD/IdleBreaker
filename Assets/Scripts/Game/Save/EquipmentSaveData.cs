using System;
using System.Collections.Generic;

[Serializable]
public class EquipmentSaveData
{
    public int NextUid = 1;
    public List<EquipmentItemSaveData> Items = new List<EquipmentItemSaveData>();
    public List<int> EquippedUids = new List<int>();
}

[Serializable]
public class EquipmentItemSaveData
{
    public int Uid;
    public string Id;
    public int Level;
    public int Exp;
}
