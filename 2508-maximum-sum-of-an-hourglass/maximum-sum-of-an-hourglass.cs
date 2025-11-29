public class Solution
{
    public int MaxSum(int[][] grid)
    {
        var result = 0;
        var m = grid.Length;
        var n = grid[0].Length;

        var pattern = new (int Row, int Col)[]
        {
            (0, 0), (0, 1), (0, 2),
                    (1, 1),
            (2, 0), (2, 1), (2, 2),
        };

        var maxCol = pattern.Max(p => p.Col);
        var maxRow = pattern.Max(p => p.Row);

        for (var r = 0; r < m - maxRow; r++)
        for (var c = 0; c < n - maxCol; c++)
        {
            var sum = 0;
            foreach (var (dr, dc) in pattern)
                sum += grid[r + dr][c + dc];

            result = Math.Max(result, sum);
        }

        return result;
    }
}