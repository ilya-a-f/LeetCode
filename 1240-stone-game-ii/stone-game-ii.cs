public class Solution
{
    public int StoneGameII(int[] piles)
    {
        var n = piles.Length;
        var dp = new int[n + 1, n + 1];

        for (var pile = n; pile >= 0; pile--)
        {
            for (var m = 1; m <= n; m++)
            {
                var taken = 0;
                var restPiles = piles.Length - pile;
                var canTake = Math.Min(2 * m, restPiles);
                dp[pile, m] = pile == n ? 0 : int.MinValue;

                for (var x = 1; x <= canTake; x++)
                {
                    var nextM = Math.Max(m, x);
                    taken += piles[pile + x - 1];
                    var current = taken - dp[pile + x, nextM];
                    dp[pile, m] = Math.Max(dp[pile, m], current);
                }
            }
        }

        return (piles.Sum() + dp[0, 1]) / 2;
    }
}