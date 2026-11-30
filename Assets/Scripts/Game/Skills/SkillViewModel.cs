using System;

public class SkillViewModel : IDisposable
{
    private readonly string _skillId;

    private PlayerModel _playerModel;
    private SkillModel _skillModel;
    private SkillStatsModel _stats;
    private SkillData _data;

    public bool IsValid
    {
        get { return _stats != null && _data != null; }
    }

    public string DisplayName
    {
        get { return _data != null ? _data.Name : string.Empty; }
    }

    public SkillTargetMode TargetMode
    {
        get { return _stats != null ? _stats.TargetMode : SkillTargetMode.PlayerTarget; }
    }

    public float Cooldown
    {
        get { return _stats != null ? _stats.Cooldown : 0f; }
    }

    public float Range
    {
        get
        {
            if (_stats == null) { return 0f; }

            float bonus = _data != null ? _data.GetRangeBonus(Level) : 0f;
            return _stats.Range + bonus;
        }
    }

    public float Radius
    {
        get { return _data != null ? _data.Radius : 0f; }
    }

    public int HitCount
    {
        get { return _data != null ? _data.GetHitCount(Level) : 1; }
    }

    public double Chance
    {
        get { return _data != null ? _data.GetChance(Level) : 1; }
    }

    private int Level
    {
        get { return _skillModel != null ? _skillModel.GetLevel(_skillId) : 0; }
    }

    public double SubDamageRatio
    {
        get { return _data != null ? _data.SubDamageRatio : 1; }
    }

    public double Damage
    {
        get
        {
            if (_playerModel == null || _skillModel == null) { return 0; }

            return SkillDamageCalculator.GetDamage(_playerModel.AttackPower, _stats, _data, _skillModel.GetLevel(_skillId));
        }
    }

    public SkillViewModel(string skillId)
    {
        _skillId = skillId;
        _playerModel = ModelManager.Instance.PlayerModel;
        _skillModel = ModelManager.Instance.SkillModel;

        ModelManager.Instance.TryGetSkillStatsModel(skillId, out _stats);
        DataManager.Instance.Skills.TryGetById(skillId, out _data);
    }

    public void Dispose()
    {
        _playerModel = null;
        _skillModel = null;
        _stats = null;
        _data = null;
    }
}
