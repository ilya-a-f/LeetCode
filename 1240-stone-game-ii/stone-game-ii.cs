public class Solution
{
    public int StoneGameII(int[] piles)
    {
        var n = piles.Length;
        var dp = new int[n + 1][]; // Jagged array avoids bounds-check overhead of a rectangular int[,] in C#
        for (var i = 0; i <= n; i++)
        {
            dp[i] = new int[n + 1];
        }

        // Precompute suffix sums once to avoid recomputation and LINQ overhead
        var suffixSum = new int[n + 1];
        for (var i = n - 1; i >= 0; i--)
        {
            suffixSum[i] = suffixSum[i + 1] + piles[i];
        }

        for (var pile = n; pile >= 0; pile--)
        {
            for (var m = 1; m <= n; m++)
            {
                var taken = 0;
                var restPiles = n - pile; // reuse precomputed n instead of piles.Length each time
                var canTake = Math.Min(2 * m, restPiles);
                dp[pile][m] = pile == n ? 0 : int.MinValue;

                for (var x = 1; x <= canTake; x++)
                {
                    var nextM = Math.Max(m, x);
                    taken += piles[pile + x - 1];
                    var current = taken - dp[pile + x][nextM];
                    dp[pile][m] = Math.Max(dp[pile][m], current);
                }
            }
        }

        // Use precomputed suffix sum instead of piles.Sum() (LINQ) for a minor constant-factor gain
        return (suffixSum[0] + dp[0][1]) / 2;
    }
}