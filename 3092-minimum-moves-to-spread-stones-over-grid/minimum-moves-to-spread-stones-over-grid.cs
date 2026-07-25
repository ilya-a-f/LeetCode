public class Solution
{
    public int MinimumMoves(int[][] grid)
    {
        var n = grid.Length;
        var result = int.MaxValue;
        Search(i: 0, moves: 0);
        return result;

        void Search(int i, int moves)
        {
            if (moves > result)
                return;

            while (i < n * n && grid[i / n][i % n] <= 1)
                i++;

            if (i == n * n)
            {
                result = moves;
                return;
            }

            var (row1, col1) = int.DivRem(i, n);

            for (var j = 0; j < n * n; j++)
            {
                var (row2, col2) = int.DivRem(j, n);

                if (grid[row2][col2] == 0)
                {
                    grid[row2][col2] = 1;
                    grid[row1][col1] -= 1;
                    var dist = Math.Abs(row1 - row2) + Math.Abs(col1 - col2);
                    Search(i, moves + dist);
                    grid[row1][col1] += 1;
                    grid[row2][col2] = 0;
                }
            }
        }
    }
}