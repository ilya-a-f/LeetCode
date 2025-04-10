public class Solution
{
    public int MinimumOperations(int[][] grid)
    {
        var result = 0;
        var m = grid.Length;
        var n = grid[0].Length;

        for (var row = 1; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            var curr = grid[row][col];
            var prev = grid[row - 1][col];
            var need = Math.Max(curr, prev + 1);
            result += need - curr;
            grid[row][col] = need;
        }

        return result;
    }
}