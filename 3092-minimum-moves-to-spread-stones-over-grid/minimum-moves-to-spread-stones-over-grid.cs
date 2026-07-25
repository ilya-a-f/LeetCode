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

            for (var stones = grid[i][j]; stones > 1; stones--)
                multy.Add((i, j));
        }

        var used = new bool[empty.Count];
        var result = int.MaxValue;
        Search(index: 0, moves: 0);
        return result;

        void Search(int index, int moves)
        {
            if (moves >= result)
                return;

            if (index == multy.Count)
            {
                result = Math.Min(result, moves);
                return;
            }

            for (var i = 0; i < empty.Count; i++)
            {
                if (used[i])
                    continue;

                used[i] = true;
                var (x1, y1) = multy[index];
                var (x2, y2) = empty[i];
                var dist = Math.Abs(x2 - x1) + Math.Abs(y2 - y1);
                Search(index + 1, moves + dist);
                used[i] = false;
            }
        }
    }
}