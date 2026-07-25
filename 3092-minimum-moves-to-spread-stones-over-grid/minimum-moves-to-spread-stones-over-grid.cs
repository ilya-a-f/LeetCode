public class Solution
{
    public int MinimumMoves(int[][] grid)
    {
        var emptyCells = new List<(int Row, int Col)>();
        var multiCells = new List<(int Row, int Col)>();

        for (var row = 0; row < grid.Length; row++)
        for (var col = 0; col < grid.Length; col++)
        {
            if (grid[row][col] == 0)
                emptyCells.Add((row, col));

            if (grid[row][col] > 1)
                multiCells.Add((row, col));
        }

        var minMoves = int.MaxValue;
        Search(empty: 0, moves: 0);
        return minMoves;

        void Search(int empty, int moves)
        {
            if (empty == emptyCells.Count || moves >= minMoves)
            {
                minMoves = Math.Min(moves, minMoves);
                return;
            }

            foreach (var multi in multiCells)
            {
                if (grid[multi.Row][multi.Col] > 1)
                {
                    grid[multi.Row][multi.Col] -= 1;
                    var distRow = Math.Abs(emptyCells[empty].Row - multi.Row);
                    var distCol = Math.Abs(emptyCells[empty].Col - multi.Col);
                    Search(empty + 1, moves + distRow + distCol);
                    grid[multi.Row][multi.Col] += 1;
                }
            }
        }
    }
}