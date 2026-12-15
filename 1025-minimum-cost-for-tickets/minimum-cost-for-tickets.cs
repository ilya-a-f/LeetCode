public class Solution
{
    public int MincostTickets(int[] days, int[] costs)
    {
        var n = days.Length;
        var dp = new int[n];
        Array.Fill(dp, int.MaxValue);

        for (var i = 0; i < n; i++)
        {
            var prev = i > 0 ? dp[i - 1] : 0;

            for (var j = i; j < n && days[j] - days[i] < 1; j++)
                dp[j] = Math.Min(dp[j], prev + costs[0]);

            for (var j = i; j < n && days[j] - days[i] < 7; j++)
                dp[j] = Math.Min(dp[j], prev + costs[1]);

            for (var j = i; j < n && days[j] - days[i] < 30; j++)
                dp[j] = Math.Min(dp[j], prev + costs[2]);
        }

        return dp[^1];
    }
}