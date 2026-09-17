public class Solution
{
    static readonly List<int> streak = BuildStreak(maxN: 100_000);

    static List<int> BuildStreak(int maxN)
    {
         var streak = new List<int>();
         streak.Add(0);

         for (var i = 1; i <= maxN; i++)
         {
             streak.Add(streak[^1] + i);
         }

         return streak;
    }

    public int MinDays(int n)
    {
        var cache = new Dictionary<int, int>();
        var dp = new int[n + 1];
        Array.Fill(dp, int.MaxValue);
        dp[0] = -1;

        for (var score = 0; score <= n; score++)
        {
            var day = dp[score] + 1;

            for (var index = 1; index < streak.Count; index++)
            {
                var nextScore = score + streak[index];
                var nextDay = day + index;

                if (nextScore >= dp.Length)
                    break;

                dp[nextScore] = Math.Min(dp[nextScore], nextDay);
            }
        }

        return dp[n];
    }
}