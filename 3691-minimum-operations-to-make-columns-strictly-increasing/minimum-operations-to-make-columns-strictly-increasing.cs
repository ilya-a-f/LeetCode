public class Solution
{
    public int MinimumOperations(int[][] grid)
    {
        var result = 0;
        var m = grid.Length;
        var n = grid[0].Length;
        var prev = -1;
        
        for (var c = 0; c < n; c++, prev = -1)
        for (var r = 0; r < m; r++)
        {
            var num = grid[r][c];
            var next = Math.Max(num, prev + 1);
            result += next - num;
            prev = next;
        }

        return result;
    }
}