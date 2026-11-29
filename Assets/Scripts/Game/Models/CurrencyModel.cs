using System;
using System.ComponentModel;

public class CurrencyModel : ObservableModel
{
    private static readonly PropertyChangedEventArgs GoldChangedArgs = new PropertyChangedEventArgs(nameof(Gold));
    private static readonly PropertyChangedEventArgs EarnedGoldChangedArgs = new PropertyChangedEventArgs(nameof(EarnedGold));
    private static readonly PropertyChangedEventArgs ManaStoneChangedArgs = new PropertyChangedEventArgs(nameof(ManaStone));

    private double _gold;
    private double _earnedGold;
    private int _manaStone;

    public double Gold
    {
        get { return _gold; }
        private set { SetProperty(ref _gold, value, GoldChangedArgs); }
    }

    public double EarnedGold
    {
        get { return _earnedGold; }
        private set { SetProperty(ref _earnedGold, value, EarnedGoldChangedArgs); }
    }

    public int ManaStone
    {
        get { return _manaStone; }
        private set { SetProperty(ref _manaStone, value, ManaStoneChangedArgs); }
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

    public void AddManaStone(int amount)
    {
        if (amount <= 0) { return; }

        ManaStone = (int)Math.Min(int.MaxValue, (long)ManaStone + amount);
    }

    public bool TrySpendManaStone(int amount)
    {
        if (amount < 0 || ManaStone < amount) { return false; }

        ManaStone -= amount;
        return true;
    }

    public void Load(double gold, double earnedGold, int manaStone)
    {
        Gold = Math.Max(0, gold);
        EarnedGold = Math.Max(0, earnedGold);
        ManaStone = Math.Max(0, manaStone);
    }

    public void ResetGold()
    {
        Gold = 0;
        EarnedGold = 0;
    }
}
