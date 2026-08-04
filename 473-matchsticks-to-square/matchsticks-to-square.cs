public class Solution
{
    public bool Makesquare(int[] matchsticks)
    {
        var n = matchsticks.Length;
        var (perimeter, max) = (0, 0);

        foreach (var matchstick in matchsticks)
        {
            perimeter += matchstick;
            max = Math.Max(max, matchstick);
        }

        var (side, rem) = int.DivRem(perimeter, 4);
        if (n < 4 || rem != 0 || max > side)
            return false;

        Array.Sort(matchsticks);
        //Array.Reverse(matchsticks);

        var totalMasks = 1 << n;
        var dp = new int[totalMasks];
        Array.Fill(dp, int.MinValue);
        dp[0] = 0;

        for (var mask = 1; mask < totalMasks; mask++)
        for (var tmp = mask; tmp > 0; tmp = tmp & (tmp - 1))
        {
            var lowest = int.TrailingZeroCount(tmp);
            var others = mask ^ 1 << lowest;

            if (dp[others] == int.MinValue)
                continue;

            if (dp[others] + matchsticks[lowest] > side)
            {
                tmp = 0;
                continue;
            }

            dp[mask] = dp[others] + matchsticks[lowest];
            dp[mask] %= side;
            break;
        }

        return dp[totalMasks - 1] == 0;
    }
}