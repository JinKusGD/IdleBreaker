using System;
using System.Collections.Generic;
using System.Globalization;

public class RebirthAbilityData : IValidatable
{
    private const string ValuePlaceholder = "{0}";

    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double ValuePerLevel { get; set; }
    public int MaxLevel { get; set; }
    public double BaseCost { get; set; } = 1;
    public double CostGrowth { get; set; } = 1;
    public bool IsPercent { get; set; } = true;

    public List<string> Validate()
    {
        List<string> errors = new List<string>();

        if (string.IsNullOrWhiteSpace(Id))
        {
            errors.Add("Id가 비어 있습니다.");
        }

        if (string.IsNullOrWhiteSpace(Name))
        {
            errors.Add($"{Id}: Name이 비어 있습니다.");
        }

        ValidateDescription(errors);

        if (ValuePerLevel <= 0)
        {
            errors.Add($"{Id}: ValuePerLevel은 0보다 커야 합니다. ({ValuePerLevel})");
        }

        if (MaxLevel < 0)
        {
            errors.Add($"{Id}: MaxLevel은 0 이상이어야 합니다. 0은 제한 없음 ({MaxLevel})");
        }

        if (BaseCost < 0)
        {
            errors.Add($"{Id}: BaseCost는 0 이상이어야 합니다. ({BaseCost})");
        }

        if (CostGrowth < 1)
        {
            errors.Add($"{Id}: CostGrowth는 1 이상이어야 합니다. ({CostGrowth})");
        }

        return errors;
    }

    public bool IsMaxLevel(int level)
    {
        return MaxLevel > 0 && level >= MaxLevel;
    }

    public double GetValue(int level)
    {
        return ValuePerLevel * Math.Max(0, level);
    }

    public double GetUpgradeCost(int level)
    {
        return Math.Ceiling(BaseCost * Math.Pow(CostGrowth, Math.Max(0, level - 1)));
    }

    public string FormatDescription(int level)
    {
        if (string.IsNullOrEmpty(Description)) { return string.Empty; }

        double value = GetValue(level);

        if (IsPercent)
        {
            value *= 100;
        }

        return string.Format(Description, value.ToString("0.#", CultureInfo.InvariantCulture));
    }

    private void ValidateDescription(List<string> errors)
    {
        if (string.IsNullOrWhiteSpace(Description))
        {
            errors.Add($"{Id}: Description이 비어 있습니다.");
            return;
        }

        if (!Description.Contains(ValuePlaceholder))
        {
            errors.Add($"{Id}: Description에 효과 값 자리 {ValuePlaceholder}가 없습니다. ({Description})");
        }

        try
        {
            string.Format(Description, 0);
        }
        catch (FormatException)
        {
            errors.Add($"{Id}: Description 형식이 잘못되었습니다. ({Description})");
        }
    }
}
