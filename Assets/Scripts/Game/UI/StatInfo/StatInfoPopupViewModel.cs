using System;
using System.ComponentModel;
using System.Globalization;

public class StatInfoPopupViewModel : INotifyPropertyChanged, IDisposable
{
    private static readonly PropertyChangedEventArgs AllChangedArgs = new PropertyChangedEventArgs(string.Empty);

    private const string Separator = "  ·  ";
    private const string BaseLabel = "기본 ";
    private const string RebirthLabel = "환생 ";
    private const string EquipmentLabel = "장비 ";
    private const string MultiplierPrefix = "×";
    private const string MultiplierFormat = "0.##";
    private const string SkillSlotFormat = "{0} / {1}";
    private const string CooldownDetail = "환생 능력 '신속'";
    private const string CostDetail = "환생 능력 '숙련된 손길'";
    private const int RatioDigits = 4;

    private PlayerModel _playerModel;
    private SkillModel _skillModel;
    private INotifyPropertyChanged[] _observedModels;

    public event PropertyChangedEventHandler PropertyChanged;

    public string AttackValueText
    {
        get { return NumberUtility.Format(_playerModel.AttackPower); }
    }

    public string AttackDetailText
    {
        get
        {
            return BaseLabel + NumberUtility.Format(_playerModel.BaseAttackPower) + Separator
                + FormatSources(RebirthModifiers.AttackPowerMultiplier, EquipmentModifiers.AttackPowerMultiplier);
        }
    }

    public string GoldValueText
    {
        get { return FormatMultiplier(StatApplier.GoldMultiplier); }
    }

    public string GoldDetailText
    {
        get { return FormatSources(RebirthModifiers.GoldMultiplier, EquipmentModifiers.GoldMultiplier); }
    }

    public string CooldownValueText
    {
        get { return FormatBonus(StatApplier.CooldownMultiplier); }
    }

    public string CooldownDetailText
    {
        get { return CooldownDetail; }
    }

    public string CostValueText
    {
        get { return FormatBonus(RebirthModifiers.CostMultiplier); }
    }

    public string CostDetailText
    {
        get { return CostDetail; }
    }

    public string ManaStoneValueText
    {
        get { return FormatMultiplier(EquipmentModifiers.ManaStoneChanceMultiplier); }
    }

    public string ManaStoneDetailText
    {
        get { return EquipmentLabel + FormatBonus(EquipmentModifiers.ManaStoneChanceMultiplier); }
    }

    public string SkillSlotValueText
    {
        get { return string.Format(SkillSlotFormat, _skillModel.OwnedSkillIds.Count, _skillModel.MaxOwnedCount); }
    }

    public string SkillSlotDetailText
    {
        get { return RebirthLabel + "+" + RebirthModifiers.SkillSlotBonus; }
    }

    public StatInfoPopupViewModel()
    {
        ModelManager modelManager = ModelManager.Instance;

        _playerModel = modelManager.PlayerModel;
        _skillModel = modelManager.SkillModel;
        _observedModels = new INotifyPropertyChanged[]
        {
            modelManager.PlayerModel,
            modelManager.SkillModel,
            modelManager.EquipmentModel,
            modelManager.RebirthModel
        };

        foreach (INotifyPropertyChanged model in _observedModels)
        {
            model.PropertyChanged += OnModelPropertyChanged;
        }
    }

    public void Dispose()
    {
        if (_observedModels != null)
        {
            foreach (INotifyPropertyChanged model in _observedModels)
            {
                model.PropertyChanged -= OnModelPropertyChanged;
            }

            _observedModels = null;
        }

        _playerModel = null;
        _skillModel = null;
        PropertyChanged = null;
    }

    private void OnModelPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        PropertyChanged?.Invoke(this, AllChangedArgs);
    }

    private static string FormatSources(double rebirthMultiplier, double equipmentMultiplier)
    {
        return RebirthLabel + FormatBonus(rebirthMultiplier) + Separator + EquipmentLabel + FormatBonus(equipmentMultiplier);
    }

    private static string FormatBonus(double multiplier)
    {
        return NumberUtility.FormatPercent(Math.Round(multiplier - 1, RatioDigits));
    }

    private static string FormatMultiplier(double multiplier)
    {
        return MultiplierPrefix + multiplier.ToString(MultiplierFormat, CultureInfo.InvariantCulture);
    }
}
