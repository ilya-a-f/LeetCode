public class Solution
{
    public int MaxScore(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var result = int.MinValue;

        for (var row = 0; row < m; row++)
        {
            var kadane2 = Kadane2(n, col => grid[row][col]);
            result = Math.Max(result, kadane2);
        }

        for (var col = 0; col < n; col++)
        {
            var kadane2 = Kadane2(m, row => grid[row][col]);
            result = Math.Max(result, kadane2);
        }

        for (var row = 1; row < m - 1; row++)
        for (var col = 1; col < n - 1; col++)
        {
            result = Math.Max(result, grid[row][col]);
        }

        return result;

        static int Kadane2(int n, Func<int, int> get)
        {
            var prev = get(0);
            var curr = get(1);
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