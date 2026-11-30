using System;

public static class OfflineRewardCalculator
{
    public static double OfflineSeconds
    {
        get
        {
            GameManager gameManager = GameManager.Instance;

            if (gameManager == null || !gameManager.IsLoaded)
            {
                return 0;
            }

            return gameManager.OfflineSeconds;
        }
    }

    public static bool HasReward()
    {
        return CalculateGold(OfflineSeconds) > 0;
    }

    public static double CalculateGold(double offlineSeconds)
    {
        OfflineConfig config = DataManager.Instance.Config.Offline;

        if (offlineSeconds < config.MinSeconds || config.ReferenceClearSeconds <= 0) { return 0; }

        StageModel stageModel = ModelManager.Instance.StageModel;
        StageInfo stageInfo = DataManager.Instance.GetStageInfo(stageModel.Chapter, stageModel.Stage);

        if (stageInfo == null) { return 0; }

        double clearCount = offlineSeconds / config.ReferenceClearSeconds;

        return Math.Floor(stageInfo.OfflineGold * clearCount * config.Efficiency * StatApplier.GoldMultiplier);
    }
}
