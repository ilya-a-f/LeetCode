public class Solution
{
    public int[] FindBall(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var result = new int[n];

        for (var i = 0; i < n; i++)
            result[i] = i;

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            if (result[col] >= 0)
            {
                var cur = result[col];
                var pos = grid[row][cur] + cur;
                var stuck = pos < 0 || pos >= n ||
                    grid[row][pos] != grid[row][cur];
                result[col] = stuck ? -1 : pos;
            }
        }

        return result;
    }
}