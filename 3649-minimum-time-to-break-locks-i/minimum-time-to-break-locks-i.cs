public class Solution
{
    public int FindMinimumTime(IList<int> strength, int k)
    {
        var n = strength.Count;
        var totalStates = 1 << n;
        var dp = new int[totalStates];
        Array.Fill(dp, int.MaxValue);
        dp[0] = 0;

        for (var mask = 1; mask < totalStates; mask++)
        {
            var brokenCount = int.PopCount(mask) - 1;
            var x = 1 + brokenCount * k;

            for (var breakingTemp = mask; breakingTemp > 0;)
            {
                var breakingLock = int.TrailingZeroCount(breakingTemp);
                breakingTemp ^= 1 << breakingLock;

                var prevTime = dp[mask ^ (1 << breakingLock)];
                var currTime = (strength[breakingLock] + x - 1) / x;
                dp[mask] = Math.Min(dp[mask], prevTime + currTime);
            }
        }

        return dp[totalStates - 1];
    }
}