using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private const string Tag = "GameManager";
    private const int TargetFrameRate = 60;

    public static GameManager Instance { get; private set; }

    private GameData _data;

    public bool IsLoaded => _data != null;
    public StageSaveData StageSave => _data.StageSave;

    public double OfflineSeconds { get; private set; }

    public event Action ChapterChanged;
    public event Action StageChanged;
    public event Action Saving;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Screen.orientation = ScreenOrientation.Portrait;
        Application.targetFrameRate = TargetFrameRate;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void OnApplicationPause(bool isPaused)
    {
        if (isPaused)
        {
            Save();
        }
    }

    private void OnApplicationQuit()
    {
        Save();
    }

    public void LoadSaveData()
    {
        _data = SaveStorage.Load();
        _data.Normalize();

        ApplyToModels();
        OfflineSeconds = CalculateOfflineSeconds();

        if (OfflineSeconds > 0)
        {
            DebugUtility.Log($"[{Tag}] 오프라인 시간: {OfflineSeconds:F0}초");
        }
    }

    public double ConsumeOfflineSeconds()
    {
        double offlineSeconds = OfflineSeconds;

        OfflineSeconds = 0;
        return offlineSeconds;
    }

    public void Save()
    {
        if (!IsLoaded) { return; }

        Saving?.Invoke();

        CollectFromModels();
        _data.LastSaveUtcTicks = DateTime.UtcNow.Ticks;

        SaveStorage.Write(_data);
    }

    public void ChangeStage(int chapter, int stage, bool forceChapterChanged = false)
    {
        StageModel stageModel = ModelManager.Instance.StageModel;
        int previousChapter = stageModel.Chapter;

        stageModel.ChangeStage(chapter, stage);
        _data.StageSave = new StageSaveData();

        if (forceChapterChanged || stageModel.Chapter != previousChapter)
        {
            ChapterChanged?.Invoke();
        }

        StageChanged?.Invoke();
    }

    public void ResetForRebirth()
    {
        if (!IsLoaded) { return; }

        ModelManager.Instance.CurrencyModel.ResetGold();

        _data.SkillLevels = GameData.CreateDefaultSkillLevels();
        _data.MaxSkillCount = 0;

        ApplySkillToModel();

        ChangeStage(1, 1, true);
        Save();
    }

    private void ApplyToModels()
    {
        ApplyCurrencyToModel();
        ApplyStageToModel();
        ApplyRebirthToModel();
        ApplyEquipmentToModel();
        ApplySkillToModel();
        ApplyAudioSettingsToModel();
    }

    private void ApplyAudioSettingsToModel()
    {
        ModelManager.Instance.AudioSettingsModel.Load(_data.BgmVolume, _data.SfxVolume);
    }

    private void ApplyEquipmentToModel()
    {
        ModelManager.Instance.EquipmentModel.Load(_data.Equipment);
    }

    private void ApplyRebirthToModel()
    {
        ModelManager.Instance.RebirthModel.Load(_data.Rebirth);
    }

    private void ApplyCurrencyToModel()
    {
        CurrencyModel currencyModel = ModelManager.Instance.CurrencyModel;

        currencyModel.Load(_data.Gold, _data.EarnedGold, _data.ManaStone);
    }

    private void ApplyStageToModel()
    {
        StageModel stageModel = ModelManager.Instance.StageModel;

        stageModel.Load(_data.Chapter, _data.Stage);
    }

    private void ApplySkillToModel()
    {
        SkillModel skillModel = ModelManager.Instance.SkillModel;

        int maxSkillCount = _data.MaxSkillCount > 0 ? _data.MaxSkillCount : DataManager.Instance.Config.SkillUnlock.InitialMaxCount + RebirthModifiers.SkillSlotBonus;

        skillModel.Load(_data.SkillLevels, maxSkillCount);

        ModelManager.Instance.LoadSkillStats(DataManager.Instance.Skills.All);

        StatApplier.ApplyToStats();
    }

    private void CollectFromModels()
    {
        CollectCurrencyFromModel();
        CollectStageFromModel();
        CollectSkillFromModel();
        CollectRebirthFromModel();
        CollectAudioSettingsFromModel();
        CollectEquipmentFromModel();
    }

    private void CollectEquipmentFromModel()
    {
        _data.Equipment = ModelManager.Instance.EquipmentModel.CreateSaveData();
    }

    private void CollectAudioSettingsFromModel()
    {
        AudioSettingsModel audioSettingsModel = ModelManager.Instance.AudioSettingsModel;

        _data.BgmVolume = audioSettingsModel.BgmVolume;
        _data.SfxVolume = audioSettingsModel.SfxVolume;
    }

    private void CollectRebirthFromModel()
    {
        _data.Rebirth = ModelManager.Instance.RebirthModel.CreateSaveData();
    }

    private void CollectCurrencyFromModel()
    {
        CurrencyModel currencyModel = ModelManager.Instance.CurrencyModel;

        _data.Gold = currencyModel.Gold;
        _data.EarnedGold = currencyModel.EarnedGold;
        _data.ManaStone = currencyModel.ManaStone;
    }

    private void CollectStageFromModel()
    {
        StageModel stageModel = ModelManager.Instance.StageModel;

        _data.Chapter = stageModel.Chapter;
        _data.Stage = stageModel.Stage;
    }

    private void CollectSkillFromModel()
    {
        SkillModel skillModel = ModelManager.Instance.SkillModel;

        _data.SkillLevels = skillModel.CreateSaveData();
        _data.MaxSkillCount = skillModel.MaxOwnedCount;
    }

    private double CalculateOfflineSeconds()
    {
        if (_data.LastSaveUtcTicks <= 0) { return 0; }

        DateTime lastSaveTime = new DateTime(_data.LastSaveUtcTicks, DateTimeKind.Utc);

        return Math.Clamp((DateTime.UtcNow - lastSaveTime).TotalSeconds, 0, DataManager.Instance.Config.Offline.MaxSeconds);
    }
}
