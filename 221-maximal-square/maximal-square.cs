public class Solution
{
    public int MaximalSquare(char[][] matrix)
    {
        var result = 0;
        var m = matrix.Length;
        var n = matrix[0].Length;
        var dp = new int[n];
        var prev = 0;

        for (var row = 0; row < m; row++, prev = 0)
        for (var col = 0; col < n; col++)
        {
            var tmp = dp[col];

            if (matrix[row][col] == '0')
            {
                dp[col] = 0;
                continue;
            }

            var side = DP(col);
            side = Math.Min(side, DP(col - 1));
            side = Math.Min(side, prev);
            dp[col] = side += 1;
            result = Math.Max(result, side * side);
            prev = tmp;
        }

        return result;

        int DP(int col) => col >= 0 && col < n ? dp[col] : 0;
    }
}