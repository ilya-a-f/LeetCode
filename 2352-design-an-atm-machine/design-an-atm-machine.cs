public class ATM
{
    int[] denominations = [20, 50, 100, 200, 500];
    int[] storedBanknotes;

    public ATM()
    {
        storedBanknotes = new int[denominations.Length];
    }

    public void Deposit(int[] banknotesCount)
    {
        for (var i = 0; i < denominations.Length; i++)
            storedBanknotes[i] += banknotesCount[i];
    }

    public int[] Withdraw(int amount)
    {
        var withdrawBanknotes = new int[denominations.Length];

        for (var i = denominations.Length - 1; i >= 0; i--)
        {
            var have = storedBanknotes[i];
            var need = amount / denominations[i];
            var take = Math.Min(need, have);
            amount -= take * denominations[i];
            withdrawBanknotes[i] += take;
        }

        if (amount > 0)
            return [-1];

        for (var i = 0; i < denominations.Length; i++)
            storedBanknotes[i] -= withdrawBanknotes[i];

        return withdrawBanknotes;
    }
}