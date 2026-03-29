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
        var portals = BuildPortalsArray(); // Fixed-size array replaces Dictionary
        var queue = new Queue<(int, int)>();

        TryNextMove(row: 0, col: 0);

        for (var moves = 0; queue.Count > 0; moves++)
        for (var count = queue.Count; count > 0; count--)
        {
            var (r, c) = queue.Dequeue();
            if (r == m - 1 && c == n - 1)
                return moves;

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

            var idx = c - 'A'; // O(1) direct array index — no hash computation
            var list = portals[idx];

            foreach (var (pr, pc) in list)
            {
                if (visited[pr, pc])
                    continue;

                queue.Enqueue((pr, pc));
                visited[pr, pc] = true;
            }

            portals[idx] = null; // Letter consumed; all same-letter cells now visited — release list memory
        }

        List<(int, int)>[] BuildPortalsArray()
        {
            var portals = new List<(int, int)>[26]; // One fixed slot per uppercase letter

            for (var i = 0; i < m; i++)
            for (var j = 0; j < n; j++)
            {
                var c = matrix[i][j];

                if (!IsPortal(c))
                    continue;

                var idx = c - 'A';
                (portals[idx] ??= new()).Add((i, j)); // Lazy init with null-coalescing assignment
            }

            return portals;
        }
    }
}