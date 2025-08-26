public class Solution
{
    public int MaxIncreaseKeepingSkyline(int[][] grid)
    {
        var result = 0;
        var n = grid.Length;
        var rowMax = new int[n];
        var colMax = new int[n];

        for (var r = 0; r < n; r++)
        for (var c = 0; c < n; c++)
        {
            rowMax[r] = Math.Max(rowMax[r], grid[r][c]);
            colMax[c] = Math.Max(colMax[c], grid[r][c]);
        }

        for (var r = 0; r < n; r++)
        for (var c = 0; c < n; c++)
        {
            var incRow = Math.Max(rowMax[r], grid[r][c]) - grid[r][c];
            var incCol = Math.Max(colMax[c], grid[r][c]) - grid[r][c];
            result += Math.Min(incRow, incCol);
        }

        return result;
    }
}