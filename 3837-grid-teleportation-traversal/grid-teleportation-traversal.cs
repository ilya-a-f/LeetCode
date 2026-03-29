public class Solution
{
    const char Empty = '.';
    const char Obstacle = '#';

    static readonly (int, int)[] Moves =
        [(-1, 0), (+1, 0), (0, -1), (0, +1)];

    public int MinMoves(string[] matrix)
    {
        var m = matrix.Length;
        var n = matrix[0].Length;
        var dict = BuildTeleportationDict();
        var queue = new Queue<(int, int)>();
        var visited = new bool[m, n];
        TryEnqueue(0, 0);

        for (var move = 0; queue.Count > 0; move++)
        for (var count = queue.Count; count > 0; count--)
        {
            var (r, c) = queue.Dequeue();
            if (r == m - 1 && c == n - 1)
                return move;

            foreach (var (dr, dc) in Moves)
                TryEnqueue(r + dr, c + dc);
        }

        return -1;

        void TryEnqueue(int row, int col)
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
            if (!dict.TryGetValue(c, out var list))
                return;
            
            foreach (var (nr, nc) in list)
            {
                if (!visited[nr, nc])
                {
                    visited[nr, nc] = true;
                    queue.Enqueue((nr, nc));
                }
            }
        }

        Dictionary<char, List<(int, int)>> BuildTeleportationDict()
        {
            var dict = new Dictionary<char, List<(int, int)>>();

            for (var i = 0; i < m; i++)
            for (var j = 0; j < n; j++)
            {
                var c = matrix[i][j];

                if (!char.IsLetter(c))
                    continue;
                
                if (!dict.TryGetValue(c, out var list))
                    dict[c] = list = new();

                list.Add((i, j));
            }

            return dict;
        }
    }
}