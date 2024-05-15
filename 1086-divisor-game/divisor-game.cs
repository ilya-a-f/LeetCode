public class Solution
{
    Dictionary<int, bool> memo = new();

    public bool DivisorGame(int n)
    {
        if (memo.ContainsKey(n))
            return memo[n];

        var canWin = Enumerable.Range(1, n - 1).Any(x =>
            n % x == 0 && !DivisorGame(n - x));

        return memo[n] = canWin;
    }
}