public class Solution
{
    public int MinimumMoves(int[][] grid)
    {
        var n = grid.Length;
        var empty = new List<(int, int)>();
        var multy = new List<(int, int)>();

        for (var i = 0; i < n; i++)
        for (var j = 0; j < n; j++)
        {
            if (grid[i][j] == 0)
                empty.Add((i, j));

            if (grid[i][j] > 1)
                multy.Add((i, j));
        }

        var result = int.MaxValue;
        Search(index: 0, moves: 0);
        return result;

        void Search(int index, int moves)
        {
            if (index == empty.Count || moves >= result)
            {
                result = Math.Min(moves, result);
                return;
            }

            foreach (var (srcRow, srcCol) in multy)
            {
                if (grid[srcRow][srcCol] == 1)
                    continue;

                grid[srcRow][srcCol] -= 1;
                var (tgtRow, tgtCol) = empty[index];
                var dist = Math.Abs(tgtRow - srcRow) + Math.Abs(tgtCol - srcCol);
                Search(index + 1, moves + dist);
                grid[srcRow][srcCol] += 1;
            }
        }
    }
}