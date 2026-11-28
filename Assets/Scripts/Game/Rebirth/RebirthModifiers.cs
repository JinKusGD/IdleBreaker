using System;

public static class RebirthModifiers
{
    private const double MinReductionMultiplier = 0.1;

    private static RebirthConfig Config
    {
        get { return DataManager.Instance.Config.Rebirth; }
    }

    private static RebirthModel RebirthModel
    {
        get { return ModelManager.Instance.RebirthModel; }
    }

    public static int SkillSlotBonus
    {
        get { return (int)GetValue(RebirthAbilityIds.SkillSlot); }
    }

    public static double AttackPowerMultiplier
    {
        get { return GetIncreaseMultiplier(RebirthAbilityIds.AttackPower); }
    }

    public static double GoldMultiplier
    {
        get { return GetIncreaseMultiplier(RebirthAbilityIds.GoldGain); }
    }

    public static float CooldownMultiplier
    {
        get { return (float)GetReductionMultiplier(RebirthAbilityIds.Cooldown); }
    }

    public static double CostMultiplier
    {
        get { return GetReductionMultiplier(RebirthAbilityIds.CostReduction); }
    }

    public static void ApplyToStats()
    {
        ApplyAttackPower();
        ApplyCooldown();
    }

    private static void ApplyAttackPower()
    {
        PlayerModel playerModel = ModelManager.Instance.PlayerModel;

        playerModel.AttackPower = playerModel.BaseAttackPower * AttackPowerMultiplier;
    }

    private static void ApplyCooldown()
    {
        if (!DataManager.Instance.Skills.TryGetById(SkillIds.SwordAttack, out SkillData swordAttackData)) { return; }

        ModelManager.Instance.SwordAttackModel.Cooldown = swordAttackData.Cooldown * CooldownMultiplier;
    }

    private static double GetIncreaseMultiplier(string abilityId)
    {
        return 1 + GetValue(abilityId);
    }

    private static double GetReductionMultiplier(string abilityId)
    {
        return Math.Max(MinReductionMultiplier, 1 - GetValue(abilityId));
    }

    private static double GetValue(string abilityId)
    {
        RebirthAbilityData ability = Config.GetAbility(abilityId);

        if (ability == null) { return 0; }

        return ability.GetValue(RebirthModel.GetLevel(abilityId));
    }
}
