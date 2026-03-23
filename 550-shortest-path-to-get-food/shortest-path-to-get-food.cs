public class Solution
{
    const char Your = '*';
    const char Food = '#';
    const char Free = 'O';
    const char Wall = 'X';

    static readonly (int, int)[] Moves =
        [(-1, 0), (+1, 0), (0, -1), (0, +1)];

    public int GetFood(char[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var visited = new bool[m, n];
        var queue = new Queue<(int, int)>();

        EnqueueStartLocation();

        for (var length = 0; queue.Count > 0; length++)
        for (var count = queue.Count; count > 0; count--)
        {
            var (r, c) = queue.Dequeue();

            foreach (var (dr, dc) in Moves)
            {
                var row = r + dr;
                var col = c + dc;

                if (row < 0 || row >= m ||
                    col < 0 || col >= n ||
                    grid[row][col] == Wall ||
                    visited[row, col])
                    continue;

                if (grid[row][col] == Food)
                    return length + 1;

                if (grid[row][col] == Free)
                {
                    visited[row, col] = true;
                    queue.Enqueue((row, col));
                }
            }
        }

        return -1;

        void EnqueueStartLocation()
        {
            for (var i = 0; i < m; i++)
            for (var j = 0; j < n; j++)
            {
                if (grid[i][j] == Your)
                {
                    visited[i, j] = true;
                    queue.Enqueue((i, j));
                    return;
                }
            }
        }
    }
}