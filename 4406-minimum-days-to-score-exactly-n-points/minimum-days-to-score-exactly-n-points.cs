public class Solution
{
    public int MinDays(int n)
    {
        var cache = new Dictionary<int, int>();
        var dp = new int[n + 1];
        Array.Fill(dp, int.MaxValue);
        dp[0] = -1;

        for (var score = 0; score <= n; score++)
        {
            var day = dp[score] + 1;
            var streak = 0;

            for (var index = 1; score + streak < dp.Length; index++)
            {
                streak += index;
                var nextScore = score + streak;
                var nextDay = day + index;

                if (nextScore >= dp.Length)
                    break;

                dp[nextScore] = Math.Min(dp[nextScore], nextDay);
            }
        }

        return dp[n];
    }
}