using System.Collections.Generic;

public class SkillMilestoneData : IValidatable
{
    private const double DefaultDamageMultiplier = 1;

    public int Level { get; set; }
    public double DamageMultiplier { get; set; } = DefaultDamageMultiplier;
    public int HitCountBonus { get; set; }
    public double ChanceBonus { get; set; }
    public float RangeBonus { get; set; }

    public List<string> Validate()
    {
        List<string> errors = new List<string>();

        if (!double.IsFinite(DamageMultiplier) || DamageMultiplier <= 0)
        {
            errors.Add($"DamageMultiplier는 0보다 큰 유한한 숫자여야 합니다. ({DamageMultiplier})");
        }

        if (HitCountBonus < 0)
        {
            errors.Add($"HitCountBonus는 0 이상이어야 합니다. ({HitCountBonus})");
        }

        if (!double.IsFinite(ChanceBonus) || ChanceBonus < 0)
        {
            errors.Add($"ChanceBonus는 0 이상인 유한한 숫자여야 합니다. ({ChanceBonus})");
        }

        if (!float.IsFinite(RangeBonus) || RangeBonus < 0f)
        {
            errors.Add($"RangeBonus는 0 이상인 유한한 숫자여야 합니다. ({RangeBonus})");
        }

        return errors;
    }
}
