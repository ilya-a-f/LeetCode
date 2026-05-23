public class Solution
{
    public int MaxScore(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var result = int.MinValue;

        for (var r = 0; r < m; r++)
        {
            var cur = grid[r][0];

            for (var c = 1; c < n; c++)
            {
                cur = Math.Max(grid[r][c - 1] + grid[r][c], cur + grid[r][c]);
                result = Math.Max(result, cur);
            }
        }

        for (var c = 0; c < n; c++)
        {
            var kadane2 = Kadane2(m, r => grid[r][c]);
            result = Math.Max(result, kadane2);
        }

        for (var r = 1; r < m - 1; r++)
        for (var c = 1; c < n - 1; c++)
        {
            result = Math.Max(result, grid[r][c]);
        }

        return result;

        static int Kadane2(int n, Func<int, int> get)
        {
            var (prev, curr) = (get(0), get(1));
            var maxSoFar = prev + curr;
            var maxEnding = maxSoFar;

            for (var i = 2; i < n; i++)
            {
                (prev, curr) = (curr, get(i));
                maxSoFar = Math.Max(prev + curr, maxSoFar + curr);
                maxEnding = Math.Max(maxEnding, maxSoFar);
            }

            return maxEnding;
        }
    }
}