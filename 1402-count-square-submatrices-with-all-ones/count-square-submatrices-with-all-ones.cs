public class Solution
{
    public int CountSquares(int[][] matrix)
    {
        var m = matrix.Length;
        var n = matrix[0].Length;
        var dp = Array.ConvertAll(matrix, row => new int[n]);

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            var top  = (i - 1 >= 0) ? dp[i - 1][j] : 0;
            var left = (j - 1 >= 0) ? dp[i][j - 1] : 0;
            var diag = (i - 1 >= 0 && j - 1 >= 0) ? dp[i - 1][j - 1] : 0;
            var min = Math.Min(top, Math.Min(diag, left));
            dp[i][j] = matrix[i][j] * (min + 1);
        }

        return dp.Sum(row => row.Sum());
    }
}