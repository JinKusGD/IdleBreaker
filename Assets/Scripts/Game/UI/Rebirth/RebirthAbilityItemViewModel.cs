using System;
using System.ComponentModel;

public class RebirthAbilityItemViewModel : INotifyPropertyChanged, IDisposable
{
    private const string LevelFormat = "Lv. {0}";
    private const string MaxLevelText = "MAX";
    private const string NextUnlockText = "다음 환생 때 해금 가능";
    private const string LockedText = "잠김";

    private static readonly PropertyChangedEventArgs LevelChangedArgs = new PropertyChangedEventArgs(nameof(Level));
    private static readonly PropertyChangedEventArgs IsUnlockedChangedArgs = new PropertyChangedEventArgs(nameof(IsUnlocked));
    private static readonly PropertyChangedEventArgs CanUpgradeChangedArgs = new PropertyChangedEventArgs(nameof(CanUpgrade));

    private readonly int _index;
    private readonly RebirthAbilityData _data;

    private RebirthModel _rebirthModel;
    private bool _isUnlocked;
    private bool _isNextUnlock;
    private bool _canUpgrade;

    public event PropertyChangedEventHandler PropertyChanged;

    public string Name
    {
        get
        {
            if (_data == null)
            {
                return string.Empty;
            }

            return _data.Name;
        }
    }

    public int Level
    {
        get
        {
            if (_data == null || _rebirthModel == null)
            {
                return 0;
            }

            return _rebirthModel.GetLevel(_data.Id);
        }
    }

    public bool IsUnlocked
    {
        get { return _isUnlocked; }
    }

    public bool IsMaxLevel
    {
        get { return _data == null || _data.IsMaxLevel(Level); }
    }

    public bool CanUpgrade
    {
        get { return _canUpgrade; }
    }

    public string LevelText
    {
        get
        {
            if (!_isUnlocked)
            {
                return string.Empty;
            }

            return string.Format(LevelFormat, Level);
        }
    }

    public string EffectText
    {
        get
        {
            if (_data == null)
            {
                return string.Empty;
            }

            return _data.FormatDescription(Math.Max(1, Level));
        }
    }

    public string CostText
    {
        get
        {
            if (IsMaxLevel)
            {
                return MaxLevelText;
            }

            return NumberUtility.Format(RebirthService.GetUpgradeCost(_data));
        }
    }

    public string LockText
    {
        get
        {
            if (_isNextUnlock)
            {
                return NextUnlockText;
            }

            return LockedText;
        }
    }

    public RebirthAbilityItemViewModel(int index)
    {
        _index = index;

        if (index >= 0 && index < RebirthService.Abilities.Count)
        {
            _data = RebirthService.Abilities[index];
        }

        _rebirthModel = ModelManager.Instance.RebirthModel;
        _rebirthModel.PropertyChanged += OnRebirthModelPropertyChanged;
        _rebirthModel.AbilityLevelChanged += OnAbilityLevelChanged;

        _isUnlocked = RebirthService.IsUnlocked(_index);
        _isNextUnlock = IsNextUnlock();
        _canUpgrade = RebirthService.CanUpgrade(_data);
    }

    public void Dispose()
    {
        if (_rebirthModel != null)
        {
            _rebirthModel.PropertyChanged -= OnRebirthModelPropertyChanged;
            _rebirthModel.AbilityLevelChanged -= OnAbilityLevelChanged;
            _rebirthModel = null;
        }

        _isUnlocked = false;
        _isNextUnlock = false;
        _canUpgrade = false;
        PropertyChanged = null;
    }

    public bool Upgrade()
    {
        if (_rebirthModel == null) { return false; }

        return RebirthService.TryUpgrade(_data);
    }

    private void OnRebirthModelPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(RebirthModel.UnlockedCount):
                UpdateLockState();
                UpdateCanUpgrade();
                break;
            case nameof(RebirthModel.Points):
                UpdateCanUpgrade();
                break;
        }
    }

    private void OnAbilityLevelChanged(string abilityId)
    {
        if (_data == null || abilityId != _data.Id) { return; }

        PropertyChanged?.Invoke(this, LevelChangedArgs);
        UpdateCanUpgrade();
    }

    private void UpdateLockState()
    {
        bool isUnlocked = RebirthService.IsUnlocked(_index);
        bool isNextUnlock = IsNextUnlock();

        if (isUnlocked == _isUnlocked && isNextUnlock == _isNextUnlock) { return; }

        _isUnlocked = isUnlocked;
        _isNextUnlock = isNextUnlock;
        PropertyChanged?.Invoke(this, IsUnlockedChangedArgs);
    }

    private bool IsNextUnlock()
    {
        return _rebirthModel != null && _index == _rebirthModel.UnlockedCount;
    }

    private void UpdateCanUpgrade()
    {
        bool canUpgrade = RebirthService.CanUpgrade(_data);

        if (canUpgrade == _canUpgrade) { return; }

        _canUpgrade = canUpgrade;
        PropertyChanged?.Invoke(this, CanUpgradeChangedArgs);
    }
}
