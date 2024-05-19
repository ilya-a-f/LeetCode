public class Solution
{
    static Dictionary<int, bool> memo = new();

    public bool DivisorGame(int n)
    {
        if (memo.ContainsKey(n))
            return memo[n];

        for (var x = 1; x * x < n; x++)
            if (n % x == 0 && !DivisorGame(n - x))
                return memo[n] = true;

        return memo[n] = false;
    }
}