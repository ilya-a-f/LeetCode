public class Solution
{
    public int MinimumOperations(int[][] grid)
    {
        var result = 0;
        var m = grid.Length;
        var n = grid[0].Length;
        var max = int.MinValue;

        for (var col = 0; col < n; col++, max = int.MinValue)
        for (var row = 0; row < m; row++)
        {
            var val = grid[row][col];
            max = Math.Max(max + 1, val);
            result += max - val;
        }

        return result;
    }
}