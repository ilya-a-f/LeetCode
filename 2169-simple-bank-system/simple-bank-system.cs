using static System.Runtime.CompilerServices.Unsafe;
using System.Runtime.CompilerServices;

public class Bank
{
    private long[] balance;

    public Bank(long[] balance) => this.balance = balance.ToArray();

    [MethodImpl(MethodImplOptions.Synchronized)]
    public bool Transfer(int account1, int account2, long money)
    {
        var acc1 = Account.Create(balance, account1);
        var acc2 = Account.Create(balance, account2);

        if (!acc2.CanCredit(money) ||
            !acc1.CanDebit(money))
            return false;

        acc2.Credit(money);
        acc1.Debit(money);
        return true;
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public bool Deposit(int account, long money)
    {
        var acc = Account.Create(balance, account);

        if (!acc.CanCredit(money))
            return false;

        acc.Credit(money);
        return true;
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public bool Withdraw(int account, long money)
    {
        var acc = Account.Create(balance, account);

        if (!acc.CanDebit(money))
            return false;

        acc.Debit(money);
        return true;
    }
}

ref struct Account
{
    private ref long MoneyRef;

    public bool CanCredit(long money) => IsValid && checked(MoneyRef + money) >= 0;

    public bool CanDebit(long money) => IsValid && checked(MoneyRef - money) >= 0;

    public void Credit(long money) => MoneyRef = checked(MoneyRef + money);

    public void Debit(long money) => MoneyRef = checked(MoneyRef - money);

    private bool IsValid => !IsNullRef(ref MoneyRef) && MoneyRef >= 0;

    public static Account Create(long[] balance, int number)
    {
        number -= 1;
        var account = new Account();

        if (number >= 0 && number < balance.Length)
            account.MoneyRef = ref balance[number];

        return account;
    }
}