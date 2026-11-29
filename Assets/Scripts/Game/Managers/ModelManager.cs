using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class ModelManager
{
    private static ModelManager _instance;

    public static ModelManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new ModelManager();
            }

            return _instance;
        }
    }

    public PlayerModel PlayerModel { get; } = new PlayerModel(moveSpeed: 5.0f, attackPower: 3.0);
    public CurrencyModel CurrencyModel { get; } = new CurrencyModel();
    public StageModel StageModel { get; } = new StageModel();
    public SkillModel SkillModel { get; } = new SkillModel();
    public RebirthModel RebirthModel { get; } = new RebirthModel();
    public AudioSettingsModel AudioSettingsModel { get; } = new AudioSettingsModel();
    public EquipmentModel EquipmentModel { get; } = new EquipmentModel();

    private readonly Dictionary<string, SkillStatsModel> _skillStatsById = new Dictionary<string, SkillStatsModel>(StringComparer.OrdinalIgnoreCase);

    public IEnumerable<SkillStatsModel> AllSkillStats
    {
        get { return _skillStatsById.Values; }
    }

    private ModelManager() { }

    public bool TryGetSkillStats(string skillId, out ISkillStatsModel stats)
    {
        stats = null;

        if (!TryGetSkillStatsModel(skillId, out SkillStatsModel model)) { return false; }

        stats = model;
        return true;
    }

    public bool TryGetSkillStatsModel(string skillId, out SkillStatsModel stats)
    {
        stats = null;

        if (string.IsNullOrEmpty(skillId)) { return false; }

        return _skillStatsById.TryGetValue(skillId, out stats);
    }

    public void LoadSkillStats(IEnumerable<SkillData> skills)
    {
        foreach (SkillData data in skills)
        {
            if (data == null || string.IsNullOrEmpty(data.Id)) { continue; }

            if (!_skillStatsById.TryGetValue(data.Id, out SkillStatsModel stats))
            {
                stats = new SkillStatsModel(data.Id);
                _skillStatsById.Add(data.Id, stats);
            }

            stats.Load(data);
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetInstance()
    {
        _instance = null;
    }
}
