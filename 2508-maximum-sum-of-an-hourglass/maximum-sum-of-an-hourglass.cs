public class Solution
{
    public int MaxSum(int[][] grid)
    {
        var result = 0;
        var m = grid.Length;
        var n = grid[0].Length;
        var (width, height) = (3, 3);
        var hourglass = new (int, int)[]
        {
            (-1, -1), (-1, 0), (-1, +1),
                      ( 0, 0),
            (+1, -1), (+1, 0), (+1, +1),
        };

        for (var r = height / 2; r < m - height / 2; r++)
        for (var c = width  / 2; c < n - width  / 2; c++)
        {
            var sum = 0;
            foreach (var (dr, dc) in hourglass)
                sum += grid[r + dr][c + dc];

            result = Math.Max(result, sum);
        }

        return result;
    }
}