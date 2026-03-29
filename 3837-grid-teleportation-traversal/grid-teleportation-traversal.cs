public class Solution
{
    const char Empty = '.';
    const char Obstacle = '#';
    static bool IsPortal(char c) => char.IsLetter(c);

    static readonly (int, int)[] Moves =
        [(-1, 0), (+1, 0), (0, -1), (0, +1)];

    public int MinMoves(string[] matrix)
    {
        var m = matrix.Length;
        var n = matrix[0].Length;
        var visited = new bool[m, n];
        var portals = BuildPortalsDict();
        var queue = new Queue<(int, int)>();

        TryNextMove(row: 0, col: 0);

        for (var move = 0; queue.Count > 0; move++)
        for (var count = queue.Count; count > 0; count--)
        {
            var (r, c) = queue.Dequeue();
            if (r == m - 1 && c == n - 1)
                return move;

            foreach (var (dr, dc) in Moves)
                TryNextMove(r + dr, c + dc);
        }

        return -1;

        void TryNextMove(int row, int col)
        {
            if (row < 0 || row >= m ||
                col < 0 || col >= n ||
                visited[row, col])
                return;

            if (matrix[row][col] == Obstacle)
                return;

            queue.Enqueue((row, col));
            visited[row, col] = true;

            var c = matrix[row][col];
            if (!IsPortal(c))
                return;

            foreach (var (pr, pc) in portals[c])
            {
                if (visited[pr, pc])
                    continue;

                queue.Enqueue((pr, pc));
                visited[pr, pc] = true;
            }
        }

        Dictionary<char, List<(int, int)>> BuildPortalsDict()
        {
            var portals = new Dictionary<char, List<(int, int)>>();

            for (var i = 0; i < m; i++)
            for (var j = 0; j < n; j++)
            {
                var c = matrix[i][j];

                if (!IsPortal(c))
                    continue;
                
                if (!portals.TryGetValue(c, out var list))
                    portals[c] = list = new();

                list.Add((i, j));
            }

            return portals;
        }
    }
}