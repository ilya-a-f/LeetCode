public class Solution
{
    public int CountServers(int[][] grid)
    {
        var result = 0;
        var m = grid.Length;
        var n = grid[0].Length;
        var rows = new int[m];
        var cols = new int[n];

        for (var r = 0; r < m; r++)
        for (var c = 0; c < n; c++)
        {
            result  += grid[r][c];
            rows[r] += grid[r][c];
            cols[c] += grid[r][c];
        }

        for (var r = 0; r < m; r++)
        for (var c = 0; c < n; c++)
        {
            if (grid[r][c] == 1 &&
                rows[r] == 1 &&
                cols[c] == 1)
                result -=1;
        }

        return result;
    }
}