public class Solution
{
    public int MaxScore(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var result = int.MinValue;

        for (var r = 0; r < m; r++)
        {
            var cur = grid[r][0];

            for (var c = 1; c < n; c++)
            {
                var take2 = grid[r][c - 1] + grid[r][c];
                cur = Math.Max(take2, cur + grid[r][c]);
                result = Math.Max(result, cur);
            }
        }

        for (var c = 0; c < n; c++)
        {
            var cur = grid[0][c];

            for (var r = 1; r < m; r++)
            {
                var take2 = grid[r - 1][c] + grid[r][c];
                cur = Math.Max(take2, cur + grid[r][c]);
                result = Math.Max(result, cur);
            }
        }

        for (var r = 1; r < m - 1; r++)
        for (var c = 1; c < n - 1; c++)
        {
            result = Math.Max(result, grid[r][c]);
        }

        return result;
    }
}