public class Solution
{
    readonly int Width = 3;
    readonly int Height = 3;
    readonly (int, int)[] Hourglass =
    [
        (-1, -1), (-1, 0), (-1, +1),
                  ( 0, 0),
        (+1, -1), (+1, 0), (+1, +1),
    ];

    public int MaxSum(int[][] grid)
    {
        var result = 0;
        var m = grid.Length;
        var n = grid[0].Length;

        for (var r = Height / 2; r < m - Height / 2; r++)
        for (var c = Width  / 2; c < n - Width  / 2; c++)
        {
            var sum = 0;
            foreach (var (dr, dc) in Hourglass)
                sum += grid[r + dr][c + dc];

            result = Math.Max(result, sum);
        }

        return result;
    }
}