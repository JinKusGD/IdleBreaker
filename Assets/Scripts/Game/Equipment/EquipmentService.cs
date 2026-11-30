using System;
using System.Collections.Generic;
using Random = UnityEngine.Random;

public static class EquipmentService
{
    private const string Tag = "EquipmentService";
    private const int ManaStoneDropAmount = 1;

    public const int SingleDrawCount = 1;
    public const int TenDrawCount = 10;

    private static readonly EquipmentSlot[] Slots = (EquipmentSlot[])Enum.GetValues(typeof(EquipmentSlot));

    private static readonly List<EquipmentData> CandidateBuffer = new List<EquipmentData>();
    private static readonly List<EquipmentData> DrawBuffer = new List<EquipmentData>();
    private static readonly HashSet<EquipmentItem> MaterialSet = new HashSet<EquipmentItem>();

    private static EquipmentModel Equipment
    {
        get { return ModelManager.Instance.EquipmentModel; }
    }

    private static CurrencyModel Currency
    {
        get { return ModelManager.Instance.CurrencyModel; }
    }

    private static EquipmentConfig Config
    {
        get { return DataManager.Instance.Config.Equipment; }
    }

    public static int GetDrawCost(int count)
    {
        if (count <= 0) { return 0; }

        if (count == TenDrawCount)
        {
            return Config.TenDrawCost;
        }

        return Config.SingleDrawCost * count;
    }

    public static bool CanDraw(int count)
    {
        return count > 0 && Currency.ManaStone >= GetDrawCost(count);
    }

    public static bool TryDraw(int count, List<EquipmentItem> results)
    {
        results.Clear();

        if (!CanDraw(count)) { return false; }

        DrawBuffer.Clear();

        for (int i = 0; i < count; i++)
        {
            EquipmentData data = DrawOne();

            if (data == null) { return false; }

            DrawBuffer.Add(data);
        }

        if (!Currency.TrySpendManaStone(GetDrawCost(count))) { return false; }

        Equipment.AddItems(DrawBuffer, results);
        return true;
    }

    public static double GetValue(EquipmentItem item)
    {
        if (item == null) { return 0; }

        return GetValue(item.Data, item.Level);
    }

    public static double GetValue(EquipmentData data, int level)
    {
        return data.BaseValue * (1 + Config.LevelValueGrowth * (level - 1));
    }

    public static bool IsMaxLevel(int level)
    {
        return level >= Config.MaxLevel;
    }

    public static int GetRequiredExp(int level)
    {
        if (IsMaxLevel(level)) { return 0; }

        return Config.LevelUpExp[Math.Max(level, 1) - 1];
    }

    public static int GetMaterialExp(EquipmentItem material)
    {
        if (material == null) { return 0; }

        EquipmentGradeData grade = Config.GetGrade(material.Data.Grade);

        if (grade == null) { return 0; }

        return grade.Exp;
    }

    public static bool CanUseAsMaterial(EquipmentItem target, EquipmentItem material)
    {
        if (target == null || material == null || target == material) { return false; }

        if (material.Data.Slot != target.Data.Slot) { return false; }

        if (Equipment.IsEquipped(material)) { return false; }

        return Equipment.Contains(material);
    }

    public static void GetMaterialCandidates(EquipmentItem target, List<EquipmentItem> results)
    {
        results.Clear();

        foreach (EquipmentItem item in Equipment.Items)
        {
            if (CanUseAsMaterial(target, item))
            {
                results.Add(item);
            }
        }
    }

    public static int GetTotalMaterialExp(List<EquipmentItem> materials)
    {
        int total = 0;

        foreach (EquipmentItem material in materials)
        {
            total += GetMaterialExp(material);
        }

        return total;
    }

    public static void PreviewEnhance(EquipmentItem target, int gainedExp, out int level, out int exp)
    {
        level = target.Level;
        exp = target.Exp + gainedExp;

        while (!IsMaxLevel(level) && exp >= GetRequiredExp(level))
        {
            exp -= GetRequiredExp(level);
            level++;
        }

        if (IsMaxLevel(level))
        {
            exp = 0;
        }
    }

    public static bool CanEnhance(EquipmentItem target, List<EquipmentItem> materials)
    {
        if (target == null || materials == null || materials.Count == 0) { return false; }

        if (IsMaxLevel(target.Level)) { return false; }

        if (!Equipment.Contains(target)) { return false; }

        return AreMaterialsValid(target, materials);
    }

    public static bool TryEnhance(EquipmentItem target, List<EquipmentItem> materials)
    {
        if (!CanEnhance(target, materials)) { return false; }

        PreviewEnhance(target, GetTotalMaterialExp(materials), out int level, out int exp);

        Equipment.RemoveItems(materials);
        Equipment.SetProgress(target, level, exp);

        if (Equipment.IsEquipped(target))
        {
            StatApplier.ApplyToStats();
        }

        return true;
    }

    public static bool TryEquip(EquipmentItem item)
    {
        if (!Equipment.Equip(item)) { return false; }

        StatApplier.ApplyToStats();
        return true;
    }

    public static int RollManaStone()
    {
        StageData stageData;

        if (!DataManager.Instance.Stages.TryGet(ModelManager.Instance.StageModel.Stage, out stageData)) { return 0; }

        double chance = stageData.ManaStoneChance * EquipmentModifiers.ManaStoneChanceMultiplier;

        if (Random.value >= chance) { return 0; }

        Currency.AddManaStone(ManaStoneDropAmount);
        return ManaStoneDropAmount;
    }

    private static bool AreMaterialsValid(EquipmentItem target, List<EquipmentItem> materials)
    {
        MaterialSet.Clear();

        foreach (EquipmentItem material in materials)
        {
            if (!CanUseAsMaterial(target, material) || !MaterialSet.Add(material))
            {
                MaterialSet.Clear();
                return false;
            }
        }

        MaterialSet.Clear();
        return true;
    }

    private static EquipmentData DrawOne()
    {
        EquipmentGrade grade = DrawGrade();
        EquipmentSlot slot = Slots[Random.Range(0, Slots.Length)];

        DataManager.Instance.Equipments.GetCandidates(slot, grade, CandidateBuffer);

        if (CandidateBuffer.Count == 0)
        {
            DebugUtility.LogError($"[{Tag}] {slot} {grade} 장비가 없어 뽑기를 할 수 없습니다.");
            return null;
        }

        return CandidateBuffer[Random.Range(0, CandidateBuffer.Count)];
    }

    private static EquipmentGrade DrawGrade()
    {
        double totalWeight = 0;

        foreach (EquipmentGradeData grade in Config.Grades)
        {
            totalWeight += grade.Weight;
        }

        double roll = Random.value * totalWeight;
        EquipmentGrade lastDrawable = Config.Grades[0].Grade;

        foreach (EquipmentGradeData grade in Config.Grades)
        {
            if (grade.Weight <= 0) { continue; }

            if (roll < grade.Weight)
            {
                return grade.Grade;
            }

            roll -= grade.Weight;
            lastDrawable = grade.Grade;
        }

        return lastDrawable;
    }
}
