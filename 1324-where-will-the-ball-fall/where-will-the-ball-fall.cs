public class Solution
{
    public int[] FindBall(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var result = new int[n];

        for (var i = 0; i < n; i++)
            result[i] = Track(grid, i);

        return result;
    }

    int Track(int[][] grid, int col)
    {
        var m = grid.Length;
        var n = grid[0].Length;

        for (var row = 0; row < m; row++)
        {
            var b = grid[row][col];
            col  += grid[row][col];

            if (col < 0 || col >= n ||
                grid[row][col] != b)
                return -1;
        }

        return col;
    }
}