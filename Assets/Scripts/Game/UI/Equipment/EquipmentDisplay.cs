using UnityEngine;

public static class EquipmentDisplay
{
    private const string NormalName = "노말";
    private const string RareName = "레어";
    private const string UniqueName = "유니크";

    private const string AttackPowerOptionName = "공격력";
    private const string GoldOptionName = "골드 획득량";
    private const string ManaStoneOptionName = "마정석 획득 확률";

    private const string LevelFormat = "Lv. {0}";
    private const string MaxLevelSuffix = " (MAX)";
    private const string ExpFormat = "경험치 {0} / {1}";

    private static readonly Color NormalColor = new Color32(200, 208, 220, 255);
    private static readonly Color RareColor = new Color32(79, 163, 255, 255);
    private static readonly Color UniqueColor = new Color32(255, 176, 32, 255);
    private static readonly Color InvalidColor = Color.white;

    public static string GetGradeName(EquipmentGrade grade)
    {
        switch (grade)
        {
            case EquipmentGrade.Normal:
                return NormalName;
            case EquipmentGrade.Rare:
                return RareName;
            case EquipmentGrade.Unique:
                return UniqueName;
            default:
                return grade.ToString();
        }
    }

    public static Color GetGradeColor(EquipmentGrade grade)
    {
        switch (grade)
        {
            case EquipmentGrade.Normal:
                return NormalColor;
            case EquipmentGrade.Rare:
                return RareColor;
            case EquipmentGrade.Unique:
                return UniqueColor;
            default:
                return InvalidColor;
        }
    }

    public static string GetOptionName(EquipmentSlot slot)
    {
        switch (slot)
        {
            case EquipmentSlot.Sword:
                return AttackPowerOptionName;
            case EquipmentSlot.Helmet:
                return GoldOptionName;
            case EquipmentSlot.Shield:
                return ManaStoneOptionName;
            default:
                return slot.ToString();
        }
    }

    public static string GetOptionText(EquipmentSlot slot, double value)
    {
        return GetOptionName(slot) + " " + NumberUtility.FormatPercent(value);
    }

    public static string GetLevelText(int level, bool isMaxLevel)
    {
        if (isMaxLevel)
        {
            return GetShortLevelText(level) + MaxLevelSuffix;
        }

        return GetShortLevelText(level);
    }

    public static string GetShortLevelText(int level)
    {
        return string.Format(LevelFormat, level);
    }

    public static string GetExpText(int exp, int requiredExp)
    {
        return string.Format(ExpFormat, exp, requiredExp);
    }
}
