using System;
using System.Collections.Generic;

public class EquipmentGradeData : IValidatable
{
    public int Exp { get; set; }

    private EquipmentGrade _grade;
    private double _weight;

    private bool _hasGrade;
    private bool _hasWeight;

    public EquipmentGrade Grade
    {
        get { return _grade; }
        set
        {
            _grade = value;
            _hasGrade = true;
        }
    }

    public double Weight
    {
        get { return _weight; }
        set
        {
            _weight = value;
            _hasWeight = true;
        }
    }

    public List<string> Validate()
    {
        List<string> errors = new List<string>();

        ValidateGrade(errors);
        ValidateWeight(errors);

        if (Exp <= 0)
        {
            errors.Add($"Exp는 0보다 커야 합니다. ({Exp})");
        }

        return errors;
    }

    private void ValidateGrade(List<string> errors)
    {
        if (!_hasGrade)
        {
            errors.Add("Grade가 없거나 읽을 수 없습니다.");
        }
        else if (!Enum.IsDefined(typeof(EquipmentGrade), Grade))
        {
            errors.Add($"Grade 값이 올바르지 않습니다. ({Grade})");
        }
    }

    private void ValidateWeight(List<string> errors)
    {
        if (!_hasWeight)
        {
            errors.Add("Weight가 없거나 읽을 수 없습니다. 뽑지 않을 등급이면 0을 적으세요.");
        }
        else if (!double.IsFinite(Weight) || Weight < 0)
        {
            errors.Add($"Weight는 0 이상인 유한한 숫자여야 합니다. ({Weight})");
        }
    }
}
