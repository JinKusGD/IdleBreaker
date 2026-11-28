using System;
using System.Collections.Generic;
using System.ComponentModel;

public class RebirthModel : ObservableModel
{
    private static readonly PropertyChangedEventArgs RebirthCountChangedArgs = new PropertyChangedEventArgs(nameof(RebirthCount));
    private static readonly PropertyChangedEventArgs PointsChangedArgs = new PropertyChangedEventArgs(nameof(Points));
    private static readonly PropertyChangedEventArgs UnlockedCountChangedArgs = new PropertyChangedEventArgs(nameof(UnlockedCount));

    private readonly Dictionary<string, int> _abilityLevels = new Dictionary<string, int>();

    private int _rebirthCount;
    private double _points;
    private int _unlockedCount;

    public int RebirthCount
    {
        get { return _rebirthCount; }
        private set { SetProperty(ref _rebirthCount, value, RebirthCountChangedArgs); }
    }

    public double Points
    {
        get { return _points; }
        private set { SetProperty(ref _points, value, PointsChangedArgs); }
    }

    public int UnlockedCount
    {
        get { return _unlockedCount; }
        private set { SetProperty(ref _unlockedCount, value, UnlockedCountChangedArgs); }
    }

    public event Action<string> AbilityLevelChanged;

    public int GetLevel(string abilityId)
    {
        if (string.IsNullOrEmpty(abilityId)) { return 0; }

        _abilityLevels.TryGetValue(abilityId, out int level);
        return level;
    }

    public void AddPoints(double amount)
    {
        if (amount <= 0) { return; }

        Points += amount;
    }

    public bool TrySpendPoints(double amount)
    {
        if (amount < 0 || Points < amount) { return false; }

        Points -= amount;
        return true;
    }

    public void IncreaseRebirthCount()
    {
        RebirthCount++;
    }

    public bool Unlock(string abilityId)
    {
        if (string.IsNullOrEmpty(abilityId) || GetLevel(abilityId) > 0) { return false; }

        _abilityLevels[abilityId] = 1;
        UnlockedCount++;
        AbilityLevelChanged?.Invoke(abilityId);
        return true;
    }

    public bool LevelUp(string abilityId)
    {
        int level = GetLevel(abilityId);

        if (level <= 0) { return false; }

        _abilityLevels[abilityId] = level + 1;
        AbilityLevelChanged?.Invoke(abilityId);
        return true;
    }

    public void Load(RebirthSaveData data)
    {
        data ??= new RebirthSaveData();

        LoadAbilityLevels(data.AbilityLevels);

        RebirthCount = Math.Max(0, data.RebirthCount);
        Points = Math.Max(0, data.Points);
        UnlockedCount = Math.Max(0, data.UnlockedCount);
    }

    public RebirthSaveData CreateSaveData()
    {
        RebirthSaveData data = new RebirthSaveData();

        data.RebirthCount = RebirthCount;
        data.Points = Points;
        data.UnlockedCount = UnlockedCount;
        data.AbilityLevels = new Dictionary<string, int>(_abilityLevels);

        return data;
    }

    private void LoadAbilityLevels(Dictionary<string, int> abilityLevels)
    {
        _abilityLevels.Clear();

        if (abilityLevels == null) { return; }

        foreach (KeyValuePair<string, int> pair in abilityLevels)
        {
            if (string.IsNullOrEmpty(pair.Key) || pair.Value <= 0) { continue; }

            _abilityLevels[pair.Key] = pair.Value;
        }
    }
}
