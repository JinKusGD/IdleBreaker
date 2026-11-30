public class MissionRewardPopupViewModel
{
    private const double RewardGold = 100000;
    private const int RewardManaStone = 1000;
    private const string Message = "미션을 완료했습니다!";
    private const string AmountFormat = "+{0}";

    private bool _isClaimed;

    public string MessageText
    {
        get { return Message; }
    }

    public string GoldAmountText
    {
        get { return string.Format(AmountFormat, NumberUtility.Format(RewardGold)); }
    }

    public string ManaStoneAmountText
    {
        get { return string.Format(AmountFormat, NumberUtility.Format(RewardManaStone)); }
    }

    public void Claim()
    {
        if (_isClaimed) { return; }

        _isClaimed = true;

        CurrencyModel currencyModel = ModelManager.Instance.CurrencyModel;

        currencyModel.EarnGold(RewardGold);
        currencyModel.AddManaStone(RewardManaStone);
    }
}
