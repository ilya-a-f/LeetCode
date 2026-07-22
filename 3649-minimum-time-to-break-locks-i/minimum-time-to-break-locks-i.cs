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
            for (var temp = mask; temp > 0; temp = temp & (temp - 1))
            {
                var x = 1 + (int.PopCount(mask) - 1) * k;
                var breakLock = int.TrailingZeroCount(temp);
                var prevTime = dp[mask ^ (1 << breakLock)];
                var currTime = (strength[breakLock] + x - 1) / x;
                dp[mask] = Math.Min(dp[mask], prevTime + currTime);
            }
        }

        return dp[totalStates - 1];
    }
}