public class Solution
{
    public long MaxPoints(int[][] points)
    {
        var m = points.Length;
        var n = points[0].Length;
        var dp = Array.ConvertAll(points, _ => new long[n]);
        dp[0] = [..points[0]];

        //Print(points);
        //Console.WriteLine("======");

        for (var i = 1; i < m; i++)
        {
            for (long j = 0, max = dp[i - 1][0]; j < n; j++, max--)
            {
                max = Math.Max(dp[i - 1][j], max);
                dp[i][j] = Math.Max(dp[i][j], points[i][j] + max);
            }

            for (long j = n - 1, max = dp[i - 1][^1]; j >= 0; j--, max--)
            {
                max = Math.Max(dp[i - 1][j], max);
                dp[i][j] = Math.Max(dp[i][j], points[i][j] + max);
            }
        }

        //Print(dp);
        return dp[^1].Max();
    }

    void Print(long[][] points)
    {
        for (var i = 0; i < points.Length; i++)
        {
            for (var j = 0; j < points[i].Length; j++)
                Console.Write("{0,-3:D}", points[i][j]);

            Console.WriteLine();
        }
    }

    void Print(int[][] points)
    {
        for (var i = 0; i < points.Length; i++)
        {
            for (var j = 0; j < points[i].Length; j++)
                Console.Write("{0,-3:D}", points[i][j]);

            Console.WriteLine();
        }
    }
}