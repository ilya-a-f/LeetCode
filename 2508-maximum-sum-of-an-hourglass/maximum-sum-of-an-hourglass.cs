public class Solution
{
    static readonly (int, int)[] pattern =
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

        for (var i = 1; i < m - 1; i++)
        for (var j = 1; j < n - 1; j++)
        {
            var sum = 0;
            foreach (var (dr, dc) in pattern)
                sum += grid[i + dr][j + dc];

            result = Math.Max(result, sum);
        }

        return result;
    }
}