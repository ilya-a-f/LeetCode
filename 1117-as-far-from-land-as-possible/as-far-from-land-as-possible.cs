public class Solution
{
    const int Land = 1;
    const int Water = 0;

    static readonly (int, int)[] Moves =
        [(-1, 0), (+1, 0), (0, -1), (0, +1)];

    public int MaxDistance(int[][] grid)
    {
        var distance = 0;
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

        while (queue.Count > 0)
        {
            distance += 1;

            for (var i = queue.Count; i > 0; i--)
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
                }
            }
        }

        return distance - 1;
    }
}