public class Solution
{
    public long MostPoints(int[][] questions)
    {
        var dp = new long[questions.Length];
        
        for (var i = questions.Length - 1; i >= 0; i--)
        {
            var points = questions[i][0];
            var brainpower = questions[i][1];
            var skip = dp.ElementAtOrDefault(i + 1);
            var solve = dp.ElementAtOrDefault(i + brainpower + 1);
            dp[i] = Math.Max(skip, solve + points);
        }

        return dp[0];
    }
}