public static class StatApplier
{
    public static double AttackPowerMultiplier
    {
        get { return RebirthModifiers.AttackPowerMultiplier * EquipmentModifiers.AttackPowerMultiplier; }
    }

    public static double GoldMultiplier
    {
        get { return RebirthModifiers.GoldMultiplier * EquipmentModifiers.GoldMultiplier; }
    }

    public static float CooldownMultiplier
    {
        get { return RebirthModifiers.CooldownMultiplier; }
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
}
