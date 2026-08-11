public class Solution
{
    public bool StoneGame(int[] piles)
    {
        var n = piles.Length;
        var dp = new int[n];

        for (var left = n - 2; left >= 0; left--)
        for (var right = left + 1; right < n; right++)
        {
            dp[left] = piles[left];
            var op1 = piles[right] - dp[right - 1];
            var op2 = piles[left] - dp[right];
            dp[right] = Math.Max(op1, op2);
        }

        return dp[^1] > 0;
    }
}