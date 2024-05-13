public class Solution
{
    public int MatrixScore(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;

        return Enumerable.Range(0, n).Sum(col =>
        {
            var sum = grid.Sum(row => row[col] ^ row[0]);
            return Math.Max(sum, m - sum) << n - col - 1;
        });
    }
}