public class Solution
{
    public bool Makesquare(int[] matchsticks)
    {
        if (!TryGetSide(matchsticks, out var side))
            return false;

        var totalMasks = 1 << matchsticks.Length;
        var dp = new int[totalMasks];
        Array.Sort(matchsticks);
        Array.Fill(dp, side);
        dp[0] = 0;

        for (var mask = 1; mask < totalMasks; mask++)
        for (var tmp = mask; tmp > 0; tmp = tmp & (tmp - 1))
        {
            var lowest = int.TrailingZeroCount(tmp);
            var others = mask ^ 1 << lowest;
            var length = dp[others] + matchsticks[lowest];

            if (length <= side)
            {
                dp[mask] = length % side;
                break;
            }
        }

        return dp[totalMasks - 1] == 0;
    }

    bool TryGetSide(int[] matchsticks, out int side)
    {
        var n = matchsticks.Length;
        var (max, perimeter) = (0, 0);

        foreach (var matchstick in matchsticks)
        {
            max = Math.Max(max, matchstick);
            perimeter += matchstick;
        }

        (side, var rem) = int.DivRem(perimeter, 4);
        return side >= max && rem == 0 && n >= 4;
    }
}