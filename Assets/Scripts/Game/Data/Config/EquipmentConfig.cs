using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

public class EquipmentConfig : IValidatable
{
    public int SingleDrawCost { get; set; } = 10;
    public int TenDrawCost { get; set; } = 95;
    public double LevelValueGrowth { get; set; } = 0.5;

    [JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
    public List<int> LevelUpExp { get; set; } = new List<int> { 10, 20, 40, 80 };

    [JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
    public List<EquipmentGradeData> Grades { get; set; } = CreateDefaultGrades();

    public int MaxLevel
    {
        get { return LevelUpExp.Count + 1; }
    }

    [OnDeserialized]
    private void OnDeserialized(StreamingContext context)
    {
        LevelUpExp ??= new List<int>();
        Grades ??= new List<EquipmentGradeData>();
    }

    private static List<EquipmentGradeData> CreateDefaultGrades()
    {
        return new List<EquipmentGradeData>
        {
            new EquipmentGradeData { Grade = EquipmentGrade.Normal, Weight = 70, Exp = 10 },
            new EquipmentGradeData { Grade = EquipmentGrade.Rare, Weight = 25, Exp = 30 },
            new EquipmentGradeData { Grade = EquipmentGrade.Unique, Weight = 5, Exp = 100 },
        };
    }

    public EquipmentGradeData GetGrade(EquipmentGrade grade)
    {
        foreach (EquipmentGradeData data in Grades)
        {
            if (data != null && data.Grade == grade)
            {
                return data;
            }
        }

        return null;
    }

    public List<string> Validate()
    {
        List<string> errors = new List<string>();

        if (SingleDrawCost <= 0)
        {
            errors.Add($"SingleDrawCost는 0보다 커야 합니다. ({SingleDrawCost})");
        }

        if (TenDrawCost <= 0)
        {
            errors.Add($"TenDrawCost는 0보다 커야 합니다. ({TenDrawCost})");
        }

        if (TenDrawCost > SingleDrawCost * 10)
        {
            DebugUtility.LogWarning($"[EquipmentConfig] TenDrawCost({TenDrawCost})가 SingleDrawCost × 10({SingleDrawCost * 10})보다 비쌉니다.");
        }

        if (!double.IsFinite(LevelValueGrowth) || LevelValueGrowth < 0)
        {
            errors.Add($"LevelValueGrowth는 0 이상이어야 합니다. ({LevelValueGrowth})");
        }

        if (LevelUpExp.Count == 0)
        {
            errors.Add("LevelUpExp가 비어 있습니다.");
        }

        for (int i = 0; i < LevelUpExp.Count; i++)
        {
            if (LevelUpExp[i] <= 0)
            {
                errors.Add($"LevelUpExp[{i}]는 0보다 커야 합니다. ({LevelUpExp[i]})");
            }
        }

        ValidateGrades(errors);

        return errors;
    }

    private void ValidateGrades(List<string> errors)
    {
        double totalWeight = 0;

        HashSet<EquipmentGrade> grades = new HashSet<EquipmentGrade>();

        for (int i = 0; i < Grades.Count; i++)
        {
            if (Grades[i] == null)
            {
                errors.Add($"Grades[{i}]가 비어 있습니다.");
                continue;
            }

            if (!grades.Add(Grades[i].Grade))
            {
                errors.Add($"Grades[{i}]: {Grades[i].Grade} 등급이 중복됩니다.");
            }

            foreach (string error in Grades[i].Validate())
            {
                errors.Add($"Grades[{i}].{error}");
            }

            totalWeight += Grades[i].Weight;
        }

        foreach (EquipmentGrade grade in Enum.GetValues(typeof(EquipmentGrade)))
        {
            if (GetGrade(grade) == null)
            {
                errors.Add($"Grades에 {grade} 등급이 없습니다.");
            }
        }

        if (totalWeight <= 0)
        {
            errors.Add($"Grades의 Weight 합은 0보다 커야 합니다. ({totalWeight})");
        }
    }
}
