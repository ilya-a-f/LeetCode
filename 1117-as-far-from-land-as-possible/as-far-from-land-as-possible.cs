public class Solution
{
    const int Land = 1;
    const int Water = 0;

    static readonly (int, int)[] Moves =
        [(-1, 0), (+1, 0), (0, -1), (0, +1)];

    public int MaxDistance(int[][] grid)
    {
        var result = 0;
        var n = grid.Length;
        var visited = new bool[n, n];
        var queue = new Queue<(int, int)>();

        for (var i = 0; i < n; i++)
        for (var j = 0; j < n; j++)
        {
            if (grid[i][j] == Land)
            {
                visited[i, j] = true;
                queue.Enqueue((i, j));
            }
        }

        if (queue.Count == 0 || queue.Count == n * n)
            return -1;

        for (var distance = 0; queue.Count > 0; distance++)
        for (var count = queue.Count; count > 0; count--)
        {
            var (r, c) = queue.Dequeue();
                
            foreach (var (dr, dc) in Moves)
            {
                var row = r + dr;
                var col = c + dc;

                if (row < 0 || row >= n ||
                    col < 0 || col >= n)
                    continue;

                if (grid[row][col] == Land ||
                    visited[row, col])
                    continue;

                queue.Enqueue((row, col));
                visited[row, col] = true;
                result = distance + 1;
            }
        }

        return result;
    }
}