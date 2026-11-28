public class Bank
{
    long[] balance;

    public Bank(long[] balance) => this.balance = balance;

    public bool Transfer(int account1, int account2, long money)
    {
        if (!AccountIsValid(account1 - 1))
            return false;

        if (!AccountIsValid(account2 - 1))
            return false;

        if (balance[account1 - 1] < money)
            return false;

        checked
        {
            balance[account1 - 1] -= money;
            balance[account2 - 1] += money;
        }

        return true;
    }

    public bool Deposit(int account, long money)
    {
        if (!AccountIsValid(account - 1))
            return false;

        checked
        {
            balance[account - 1] += money;
        }

        return true;
    }

    public bool Withdraw(int account, long money)
    {
        if (!AccountIsValid(account - 1))
            return false;

        if (balance[account - 1] < money)
            return false;

        checked
        {
            balance[account - 1] -= money;
        }

        return true;
    }

    public bool AccountIsValid(int account) =>
        account >= 0 && account < balance.Length;
}