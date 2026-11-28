using static System.Runtime.InteropServices.CollectionsMarshal;
using static System.Runtime.CompilerServices.Unsafe;
using System.Runtime.CompilerServices;

public class Bank
{
    int n;
    Dictionary<int, long> _balances = [];

    public Bank(long[] balances)
    {
        n = balances.Length;

        for (var i = 0; i < balances.Length; i++)
             _balances[i] = balances[i];
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public bool Transfer(int accountId1, int accountId2, long amount)
    {
        var srcAccount = Account.Create(accountId1, _balances);
        var dstAccount = Account.Create(accountId2, _balances);

        if (!dstAccount.CanCredit(amount) ||
            !srcAccount.CanDebit(amount))
            return false;

        dstAccount.Credit(amount);
        srcAccount.Debit(amount);
        return true;
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public bool Deposit(int accountId, long amount)
    {
        var account = Account.Create(accountId, _balances);

        if (!account.CanCredit(amount))
            return false;

        account.Credit(amount);
        return true;
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public bool Withdraw(int accountId, long amount)
    {
        var account = Account.Create(accountId, _balances);

        if (!account.CanDebit(amount))
            return false;

        account.Debit(amount);
        return true;
    }
}

ref struct Account
{
    private ref long _balance;

    public bool CanCredit(long amount) => IsValid && checked(_balance + amount) >= 0;

    public bool CanDebit(long amount) => IsValid && checked(_balance - amount) >= 0;

    public void Credit(long amount) => _balance = checked(_balance + amount);

    public void Debit(long amount) => _balance = checked(_balance - amount);

    public bool IsValid => !IsNullRef(ref _balance) && _balance >= 0;

    public static Account Create(int accountId, Dictionary<int, long> balances)
    {
        var index = accountId - 1;
        var account = new Account();

        if (index >= 0 && index < balances.Count)
            account._balance = ref GetValueRefOrAddDefault(balances, index, out _);

        return account;
    }
}