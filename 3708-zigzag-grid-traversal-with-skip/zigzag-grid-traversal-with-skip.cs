public class Solution
{
    public IList<int> ZigzagTraversal(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var index = 0;
        var result = new int[(m * n + 1) / 2];

        for (var row = 0; row < m; row++)
        {
            for (var col = 0; col < n; col += 2)
                result[index++] = grid[row][col];
            
            if (++row >= m)
                break;
            
            for (var col = n - 1 - n % 2; col >= 0; col -= 2)
                result[index++] = grid[row][col];
        }

        return result;
    }
}