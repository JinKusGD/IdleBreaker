using System;

public class EquipmentItem
{
    private const string Tag = "EquipmentItem";

    public const int MinLevel = 1;

    public int Uid { get; }
    public EquipmentData Data { get; }
    public int Level { get; private set; }
    public int Exp { get; private set; }

    public EquipmentItem(int uid, EquipmentData data, int level, int exp)
    {
        if (data == null)
        {
            DebugUtility.LogError($"[{Tag}] Uid {uid}: Data 없이 장비를 만들 수 없습니다.");
        }

        Uid = uid;
        Data = data;

        SetProgress(level, exp);
    }

    public void SetProgress(int level, int exp)
    {
        Level = Math.Max(MinLevel, level);
        Exp = Math.Max(0, exp);
    }
}
