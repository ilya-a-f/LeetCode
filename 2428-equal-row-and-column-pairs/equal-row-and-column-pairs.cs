public class Solution
{
    public int EqualPairs(int[][] grid)
    {
        var result = 0;
        var n = grid.Length;

        for (var r = 0; r < n; r++)
        for (var c = 0; c < n; c++)
            result += Equal(r, c) ? 1 : 0;

        return result;

        bool Equal(int r, int c)
        {
            for (var i = 0; i < n; i++)
            {
                if (grid[r][i] != grid[i][c])
                    return false;
            }

            return true;
        }
    }
}