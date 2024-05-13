public class Solution
{
    public int MatrixScore(int[][] grid)
    {
        var result = 0;
        var m = grid.Length;
        var n = grid[0].Length;

        for (var col = 0; col < n; col++)
        {
            var sum = 0;

            for (var row = 0; row < m; row++)
            {
                sum += grid[row][col] ^ grid[row][0];
            }

            result += Math.Max(sum, m - sum) << (n - col - 1);
        }

        return result;
    }
}