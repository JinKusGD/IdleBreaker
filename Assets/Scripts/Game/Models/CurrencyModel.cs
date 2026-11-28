using System;
using System.ComponentModel;

public class CurrencyModel : ObservableModel
{
    private static readonly PropertyChangedEventArgs GoldChangedArgs = new PropertyChangedEventArgs(nameof(Gold));
    private static readonly PropertyChangedEventArgs EarnedGoldChangedArgs = new PropertyChangedEventArgs(nameof(EarnedGold));

    private double _gold;
    private double _earnedGold;

    public double Gold
    {
        get => _gold;
        private set => SetProperty(ref _gold, value, GoldChangedArgs);
    }

    public double EarnedGold
    {
        get { return _earnedGold; }
        private set { SetProperty(ref _earnedGold, value, EarnedGoldChangedArgs); }
    }

    public void EarnGold(double amount)
    {
        if (amount <= 0) { return; }

        Gold += amount;
        EarnedGold += amount;
    }

    public void AddGold(double amount)
    {
        if (amount <= 0) { return; }

        Gold += amount;
    }

    public bool TrySpendGold(double amount)
    {
        if (amount < 0 || Gold < amount) { return false; }

        Gold -= amount;
        return true;
    }

    public void Load(double gold, double earnedGold)
    {
        Gold = Math.Max(0, gold);
        EarnedGold = Math.Max(0, earnedGold);
    }
}
