using System;
using System.ComponentModel;
using Cysharp.Threading.Tasks;

public class RebirthConfirmPopupViewModel : INotifyPropertyChanged, IDisposable
{
    private const string Message = "스테이지, 골드, 스킬이\n처음으로 돌아갑니다.\n환생 능력은 그대로 남습니다.\n\n보상을 하나 선택하세요.";
    private const string PointRewardFormat = "포인트 +{0}";
    private const string UnlockRewardFormat = "해금: {0}";

    private static readonly PropertyChangedEventArgs PointRewardTextChangedArgs = new PropertyChangedEventArgs(nameof(PointRewardText));

    private CurrencyModel _currencyModel;
    private double _pendingPoints;

    public event PropertyChangedEventHandler PropertyChanged;

    public string MessageText
    {
        get { return Message; }
    }

    public string PointRewardText
    {
        get { return string.Format(PointRewardFormat, NumberUtility.Format(_pendingPoints)); }
    }

    public bool HasLockedAbility
    {
        get { return RebirthService.NextLockedAbility != null; }
    }

    public string UnlockRewardText
    {
        get
        {
            RebirthAbilityData next = RebirthService.NextLockedAbility;

            if (next == null)
            {
                return string.Empty;
            }

            return string.Format(UnlockRewardFormat, next.Name);
        }
    }

    public bool CanRebirth
    {
        get { return RebirthService.CanRebirth; }
    }

    public RebirthConfirmPopupViewModel()
    {
        _currencyModel = ModelManager.Instance.CurrencyModel;
        _currencyModel.PropertyChanged += OnCurrencyModelPropertyChanged;

        _pendingPoints = RebirthService.PendingPoints;
    }

    public void Dispose()
    {
        if (_currencyModel != null)
        {
            _currencyModel.PropertyChanged -= OnCurrencyModelPropertyChanged;
            _currencyModel = null;
        }

        PropertyChanged = null;
    }

    public UniTask<bool> RebirthAsync(bool unlockAbility)
    {
        StageManager stageManager = StageManager.Instance;

        if (stageManager == null)
        {
            return UniTask.FromResult(false);
        }

        return stageManager.RebirthAsync(unlockAbility);
    }

    private void OnCurrencyModelPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(CurrencyModel.EarnedGold)) { return; }

        double pendingPoints = RebirthService.PendingPoints;

        if (pendingPoints == _pendingPoints) { return; }

        _pendingPoints = pendingPoints;
        PropertyChanged?.Invoke(this, PointRewardTextChangedArgs);
    }
}
