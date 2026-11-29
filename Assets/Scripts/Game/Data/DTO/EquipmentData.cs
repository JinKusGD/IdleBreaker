using System;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentData : IValidatable
{
    private const string Tag = "EquipmentData";
    private const double WarningBaseValue = 1;

    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public double BaseValue { get; set; }

    public string IconAddress
    {
        get { return AddressKeys.Sprites.EquipmentIconPrefix + Icon; }
    }

    public Sprite IconSprite { get; internal set; }

    private EquipmentSlot _slot;
    private EquipmentGrade _grade;
    private bool _hasSlot;
    private bool _hasGrade;

    public EquipmentSlot Slot
    {
        get { return _slot; }
        set
        {
            _slot = value;
            _hasSlot = true;
        }
    }

    public EquipmentGrade Grade
    {
        get { return _grade; }
        set
        {
            _grade = value;
            _hasGrade = true;
        }
    }

    public List<string> Validate()
    {
        List<string> errors = new List<string>();

        if (string.IsNullOrWhiteSpace(Id))
        {
            errors.Add("Id가 비어 있습니다.");
        }
        else if (Id != Id.Trim())
        {
            errors.Add($"Id 앞뒤에 공백이 있습니다. ('{Id}')");
        }

        if (string.IsNullOrWhiteSpace(Name))
        {
            errors.Add("Name이 비어 있습니다.");
        }

        ValidateSlotAndGrade(errors);
        ValidateBaseValue(errors);

        return errors;
    }

    private void ValidateSlotAndGrade(List<string> errors)
    {
        if (!_hasSlot)
        {
            errors.Add("Slot이 없거나 읽을 수 없습니다.");
        }
        else if (!Enum.IsDefined(typeof(EquipmentSlot), Slot))
        {
            errors.Add($"Slot 값이 올바르지 않습니다. ({Slot})");
        }

        if (!_hasGrade)
        {
            errors.Add("Grade가 없거나 읽을 수 없습니다.");
        }
        else if (!Enum.IsDefined(typeof(EquipmentGrade), Grade))
        {
            errors.Add($"Grade 값이 올바르지 않습니다. ({Grade})");
        }
    }

    private void ValidateBaseValue(List<string> errors)
    {
        if (!double.IsFinite(BaseValue) || BaseValue <= 0)
        {
            errors.Add($"BaseValue는 0보다 큰 유한한 숫자여야 합니다. ({BaseValue})");
            return;
        }

        if (BaseValue > WarningBaseValue)
        {
            DebugUtility.LogWarning($"[{Tag}] '{Id}' BaseValue({BaseValue})가 {WarningBaseValue}(+{WarningBaseValue * 100}%)보다 큽니다. 비율(0.1 = 10%)로 적었는지 확인하세요.");
        }
    }
}
