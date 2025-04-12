public class Solution
{
    public IList<int> ZigzagTraversal(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var result = new List<int>();

        for (var row = 0; row < m; row++)
        {
            for (var col = 0; col < n; col += 2)
                result.Add(grid[row][col]);
            
            if (++row >= m)
                break;
            
            for (var col = 1 + n % 2; col <= n; col += 2)
                result.Add(grid[row][^col]);
        }

        return result;
    }
}