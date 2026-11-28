using System;
using System.Collections.Generic;

public static class RebirthService
{
    private static RebirthModel RebirthModel
    {
        get { return ModelManager.Instance.RebirthModel; }
    }

    private static RebirthConfig Config
    {
        get { return DataManager.Instance.Config.Rebirth; }
    }

    private static CurrencyModel CurrencyModel
    {
        get { return ModelManager.Instance.CurrencyModel; }
    }

    private static StageModel StageModel
    {
        get { return ModelManager.Instance.StageModel; }
    }

    private static SkillModel SkillModel
    {
        get { return ModelManager.Instance.SkillModel; }
    }

    public static IReadOnlyList<RebirthAbilityData> Abilities
    {
        get { return Config.Abilities; }
    }

    public static double PendingPoints
    {
        get
        {
            double earnedGold = CurrencyModel.EarnedGold;

            if (earnedGold <= 0) { return 0; }

            double addPoint = Math.Pow(earnedGold / Config.PointGoldUnit, Config.PointExponent);
            return Math.Floor(addPoint);
        }
    }

    public static string MinStageText
    {
        get { return $"{Config.MinChapter}-{Config.MinStage}"; }
    }

    public static bool CanRebirth
    {
        get
        {
            if (StageModel.Chapter != Config.MinChapter)
            {
                return StageModel.Chapter > Config.MinChapter;
            }

            return StageModel.Stage >= Config.MinStage;
        }
    }

    public static RebirthAbilityData NextLockedAbility
    {
        get
        {
            int index = RebirthModel.UnlockedCount;

            if (index < 0 || index >= Config.Abilities.Count) { return null; }

            return Config.Abilities[index];
        }
    }

    public static bool IsUnlocked(int abilityIndex)
    {
        return abilityIndex >= 0 && abilityIndex < RebirthModel.UnlockedCount;
    }

    public static double GetUpgradeCost(RebirthAbilityData ability)
    {
        if (ability == null) { return 0; }

        return ability.GetUpgradeCost(RebirthModel.GetLevel(ability.Id));
    }

    public static bool CanUpgrade(RebirthAbilityData ability)
    {
        if (ability == null) { return false; }

        int level = RebirthModel.GetLevel(ability.Id);

        return level > 0 && !ability.IsMaxLevel(level) && RebirthModel.Points >= ability.GetUpgradeCost(level);
    }

    public static bool TryUpgrade(RebirthAbilityData ability)
    {
        if (!CanUpgrade(ability)) { return false; }

        double cost = GetUpgradeCost(ability);

        if (!RebirthModel.TrySpendPoints(cost)) { return false; }

        if (!RebirthModel.LevelUp(ability.Id))
        {
            RebirthModel.AddPoints(cost);
            return false;
        }

        ApplyLevelUp(ability);
        return true;
    }

    public static bool TryRebirth(bool unlockAbility)
    {
        if (!CanRebirth) { return false; }

        GameManager gameManager = GameManager.Instance;

        if (gameManager == null || !gameManager.IsLoaded) { return false; }

        if (unlockAbility)
        {
            RebirthAbilityData next = NextLockedAbility;

            if (next == null || !RebirthModel.Unlock(next.Id)) { return false; }
        }
        else
        {
            RebirthModel.AddPoints(PendingPoints);
        }

        RebirthModel.IncreaseRebirthCount();
        gameManager.ResetForRebirth();
        return true;
    }

    private static void ApplyLevelUp(RebirthAbilityData ability)
    {
        if (ability.Id == RebirthAbilityIds.SkillSlot)
        {
            SkillModel.IncreaseMaxOwnedCount((int)ability.ValuePerLevel);
        }

        RebirthModifiers.ApplyToStats();
    }
}
