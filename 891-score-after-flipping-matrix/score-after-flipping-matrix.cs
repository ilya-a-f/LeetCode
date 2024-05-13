public class Solution
{
    public int MatrixScore(int[][] grid)
    {
        return Enumerable.Range(0, grid[0].Length).Sum(col =>
        {
            var sum = grid.Sum(row => row[col] ^ row[0]);
            return Math.Max(sum, grid.Length - sum) << grid[0].Length - col - 1;
        });
    }
}