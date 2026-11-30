public class OfflineRewardPopupViewModel
{
    private const string MessageFormat = "{0} 동안 모험한 결과";
    private const string AmountFormat = "+{0}";
    private const string HourMinuteFormat = "{0}시간 {1}분";
    private const string MinuteFormat = "{0}분";
    private const int SecondsPerMinute = 60;
    private const int MinutesPerHour = 60;

    private readonly double _gold;
    private bool _isClaimed;

    public string MessageText { get; }
    public string GoldAmountText { get; }

    public OfflineRewardPopupViewModel()
    {
        double offlineSeconds = OfflineRewardCalculator.OfflineSeconds;

        _gold = OfflineRewardCalculator.CalculateGold(offlineSeconds);

        MessageText = string.Format(MessageFormat, FormatDuration(offlineSeconds));
        GoldAmountText = string.Format(AmountFormat, NumberUtility.Format(_gold));
    }

    public void Claim()
    {
        if (_isClaimed) { return; }

        _isClaimed = true;

        GameManager gameManager = GameManager.Instance;

        if (gameManager != null)
        {
            gameManager.ConsumeOfflineSeconds();
        }

        ModelManager.Instance.CurrencyModel.EarnGold(_gold);
    }

    private static string FormatDuration(double seconds)
    {
        int totalMinutes = (int)(seconds / SecondsPerMinute);
        int hours = totalMinutes / MinutesPerHour;
        int minutes = totalMinutes % MinutesPerHour;

        if (hours > 0)
        {
            return string.Format(HourMinuteFormat, hours, minutes);
        }

        return string.Format(MinuteFormat, minutes);
    }
}
