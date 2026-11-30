using System.Collections.Generic;

public class EquipmentItemComparer : IComparer<EquipmentItem>
{
    private readonly EquipmentModel _model;

    public EquipmentItemComparer(EquipmentModel model)
    {
        _model = model;
    }

    public int Compare(EquipmentItem x, EquipmentItem y)
    {
        int result = _model.IsEquipped(y).CompareTo(_model.IsEquipped(x));

        if (result != 0) { return result; }

        result = y.Data.Grade.CompareTo(x.Data.Grade);

        if (result != 0) { return result; }

        result = y.Level.CompareTo(x.Level);

        if (result != 0) { return result; }

        result = x.Data.Slot.CompareTo(y.Data.Slot);

        if (result != 0) { return result; }

        return x.Uid.CompareTo(y.Uid);
    }
}
