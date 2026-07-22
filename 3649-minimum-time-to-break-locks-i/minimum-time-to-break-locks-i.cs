public class Solution
{
    public int FindMinimumTime(IList<int> strength, int k)
    {
        var n = strength.Count;
        var totalStates = 1 << n;
        var dp = new int[totalStates];
        Array.Fill(dp, int.MaxValue);
        dp[0] = 0;

        for (var brokenCount = 0; brokenCount < n; brokenCount++)
        {
            var breakingCount = brokenCount + 1;
            var breakingMask = (1 << breakingCount) - 1;

            while (breakingMask < (1 << n))
            {
                for (var breakingTemp = breakingMask; breakingTemp > 0;)
                {
                    var breakingLock = int.TrailingZeroCount(breakingTemp);
                    breakingTemp ^= 1 << breakingLock;

                    var x = 1 + brokenCount * k;
                    var currTime = dp[breakingMask];
                    var thisTime = (strength[breakingLock] + x - 1) / x;
                    var prevTime = dp[breakingMask ^ (1 << breakingLock)];
                    dp[breakingMask] = Math.Min(currTime, thisTime + prevTime);
                }

                // Gosper's hack
                var c = breakingMask & -breakingMask;
                var r = breakingMask + c;
                breakingMask = (((r ^ breakingMask) >> 2) / c) | r;
            }
        }

        return dp[totalStates - 1];
    }
}