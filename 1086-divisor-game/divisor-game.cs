public class Solution
{
    Dictionary<int, bool> memo = new();

    public bool DivisorGame(int n)
    {
        if (memo.ContainsKey(n))
            return memo[n];

        var canWin = false;
        for (var x = 1; x < n; x++)
            canWin |= n % x == 0 && DivisorGame(n - x) == false;
        
        return memo[n] = canWin;
    }
}