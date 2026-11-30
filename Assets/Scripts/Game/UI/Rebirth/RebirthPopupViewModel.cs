using System;
using System.ComponentModel;

public class RebirthPopupViewModel : INotifyPropertyChanged, IDisposable
{
    private static readonly PropertyChangedEventArgs RebirthCountTextChangedArgs = new PropertyChangedEventArgs(nameof(RebirthCountText));
    private static readonly PropertyChangedEventArgs PointsTextChangedArgs = new PropertyChangedEventArgs(nameof(PointsText));
    private static readonly PropertyChangedEventArgs EarnedGoldTextChangedArgs = new PropertyChangedEventArgs(nameof(EarnedGoldText));
    private static readonly PropertyChangedEventArgs PendingPointsTextChangedArgs = new PropertyChangedEventArgs(nameof(PendingPointsText));
    private static readonly PropertyChangedEventArgs CanRebirthChangedArgs = new PropertyChangedEventArgs(nameof(CanRebirth));

    private RebirthModel _rebirthModel;
    private CurrencyModel _currencyModel;
    private StageModel _stageModel;

    private double _pendingPoints;
    private bool _canRebirth;

    public event PropertyChangedEventHandler PropertyChanged;

    public int AbilityCount
    {
        get { return RebirthService.Abilities.Count; }
    }

    public string RebirthCountText
    {
        get { return $"환생 {_rebirthModel.RebirthCount}회"; }
    }

    public string PointsText
    {
        get { return NumberUtility.Format(_rebirthModel.Points); }
    }

    public string EarnedGoldText
    {
        get { return $"이번 생 획득 골드 {NumberUtility.Format(_currencyModel.EarnedGold)}"; }
    }

    public string PendingPointsText
    {
        get
        {
            if (!_canRebirth)
            {
                return $"{RebirthService.MinStageText} 스테이지부터 환생할 수 있습니다";
            }

            return $"환생 시 포인트 +{NumberUtility.Format(_pendingPoints)}";
        }
    }

    public bool CanRebirth
    {
        get { return _canRebirth; }
    }

    public RebirthPopupViewModel()
    {
        ModelManager models = ModelManager.Instance;

        _rebirthModel = models.RebirthModel;
        _currencyModel = models.CurrencyModel;
        _stageModel = models.StageModel;

        _rebirthModel.PropertyChanged += OnRebirthModelPropertyChanged;
        _currencyModel.PropertyChanged += OnCurrencyModelPropertyChanged;
        _stageModel.PropertyChanged += OnStageModelPropertyChanged;

        _pendingPoints = RebirthService.PendingPoints;
        _canRebirth = RebirthService.CanRebirth;
    }

    public void Dispose()
    {
        if (_rebirthModel != null)
        {
            _rebirthModel.PropertyChanged -= OnRebirthModelPropertyChanged;
            _rebirthModel = null;
        }

        if (_currencyModel != null)
        {
            _currencyModel.PropertyChanged -= OnCurrencyModelPropertyChanged;
            _currencyModel = null;
        }

        if (_stageModel != null)
        {
            _stageModel.PropertyChanged -= OnStageModelPropertyChanged;
            _stageModel = null;
        }

        PropertyChanged = null;
    }

    private void OnRebirthModelPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(RebirthModel.RebirthCount):
                PropertyChanged?.Invoke(this, RebirthCountTextChangedArgs);
                break;
            case nameof(RebirthModel.Points):
                PropertyChanged?.Invoke(this, PointsTextChangedArgs);
                break;
        }
    }

    private void OnCurrencyModelPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(CurrencyModel.EarnedGold)) { return; }

        PropertyChanged?.Invoke(this, EarnedGoldTextChangedArgs);
        UpdateRebirthState();
    }

    private void OnStageModelPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(StageModel.Chapter):
            case nameof(StageModel.Stage):
                UpdateRebirthState();
                break;
        }
    }

    private void UpdateRebirthState()
    {
        double pendingPoints = RebirthService.PendingPoints;
        bool canRebirth = RebirthService.CanRebirth;

        bool isPendingPointsChanged = pendingPoints != _pendingPoints;
        bool isCanRebirthChanged = canRebirth != _canRebirth;

        if (!isPendingPointsChanged && !isCanRebirthChanged) { return; }

        _pendingPoints = pendingPoints;
        _canRebirth = canRebirth;
        PropertyChanged?.Invoke(this, PendingPointsTextChangedArgs);

        if (isCanRebirthChanged)
        {
            PropertyChanged?.Invoke(this, CanRebirthChangedArgs);
        }
    }
}
