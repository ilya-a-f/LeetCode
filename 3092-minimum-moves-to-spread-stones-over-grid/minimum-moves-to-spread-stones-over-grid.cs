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
            if (moves >= result)
                return;

            if (index == empty.Count)
            {
                result = moves;
                return;
            }

            var (x1, y1) = empty[index];

            foreach (var (x2, y2) in multy)
            {
                if (grid[x2][y2] == 1)
                    continue;

                grid[x2][y2] -= 1;
                var dist = Math.Abs(x2 - x1) + Math.Abs(y2 - y1);
                Search(index + 1, moves + dist);
                grid[x2][y2] += 1;
            }
        }
    }
}