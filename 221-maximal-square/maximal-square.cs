public class Solution
{
    public int MaximalSquare(char[][] matrix)
    {
        var result = 0;
        var m = matrix.Length;
        var n = matrix[0].Length;
        var dp = new int[m, n];

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            if (matrix[row][col] == '0')
                continue;

            var side = DP(row - 1, col - 1);
            side = Math.Min(side, DP(row - 1, col));
            side = Math.Min(side, DP(row, col - 1));
            dp[row, col] = side += 1;
            result = Math.Max(result, side * side);
        }

        return result;

        int DP(int row, int col) =>
            row >= 0 && row < m &&
            col >= 0 && col < n ?
            dp[row, col] : 0;
    }
}