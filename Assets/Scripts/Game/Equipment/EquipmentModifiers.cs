public static class EquipmentModifiers
{
    public static double AttackPowerMultiplier
    {
        get { return GetIncreaseMultiplier(EquipmentSlot.Sword); }
    }

    public static double GoldMultiplier
    {
        get { return GetIncreaseMultiplier(EquipmentSlot.Helmet); }
    }

    public static double ManaStoneChanceMultiplier
    {
        get { return GetIncreaseMultiplier(EquipmentSlot.Shield); }
    }

    private static double GetIncreaseMultiplier(EquipmentSlot slot)
    {
        EquipmentItem item = ModelManager.Instance.EquipmentModel.GetEquipped(slot);

        return 1 + EquipmentService.GetValue(item);
    }
}
