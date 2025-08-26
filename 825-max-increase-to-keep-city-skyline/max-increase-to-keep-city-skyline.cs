public class Solution
{
    public int MaxIncreaseKeepingSkyline(int[][] grid)
    {
        var result = 0;
        var n = grid.Length;
        Span<int> rowMax = stackalloc int[n];
        Span<int> colMax = stackalloc int[n];

        for (var r = 0; r < n; r++)
        for (var c = 0; c < n; c++)
        {
            rowMax[r] = Math.Max(rowMax[r], grid[r][c]);
            colMax[c] = Math.Max(colMax[c], grid[r][c]);
        }

        for (var r = 0; r < n; r++)
        for (var c = 0; c < n; c++)
        {
            var height = Math.Min(rowMax[r], colMax[c]);
            var increase = height - grid[r][c];
            result += increase;
        }

        return result;
    }
}