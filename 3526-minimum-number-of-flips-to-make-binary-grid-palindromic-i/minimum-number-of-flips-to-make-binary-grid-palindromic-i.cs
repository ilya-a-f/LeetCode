public class Solution
{
    public int MinFlips(int[][] grid)
    {
        int m = grid.Length;
        int n = grid[0].Length;
        int rowFlips = 0, colFlips = 0;

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n / 2; col++)
            rowFlips += grid[row][col] ^ grid[row][n - col - 1];

        for (var col = 0; col < n; col++)
        for (var row = 0; row < m / 2; row++)
            colFlips += grid[row][col] ^ grid[m - row - 1][col];

        return Math.Min(rowFlips, colFlips);
    }
}