public class Solution
{
    public int MatrixScore(int[][] grid)
    {
        var result = 0;
        var m = grid.Length;
        var n = grid[0].Length;
        Span<int> flip = stackalloc int[m];

        for (var col = 0; col < n; col++)
        {
            var sum = 0;

            for (var row = 0; row < m; row++)
            {
                if (col == 0)
                {
                    flip[row] = grid[row][col] ^ 1;
                    sum += 1;
                }
                else
                {
                    sum += grid[row][col] ^ flip[row];
                }
            }

            result += Math.Max(sum, m - sum) << n - col - 1;
        }

        return result;
    }
}