public class Solution
{
    public int MinimumObstacles(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var visited = new int[m][];

        for (var i = 0; i < m; i++)
        {
            visited[i] = new int[n];
            Array.Fill(visited[i], int.MaxValue);
        }

        var queue = new Queue<(int, int)>();
        queue.Enqueue((0, 0));
        visited[0][0] = 0;

        while (queue.Any())
        {
            var (r, c) = queue.Dequeue();

            foreach (var (dr, dc) in moves)
            {
                var nr = r + dr;
                var nc = c + dc;

                if (nr >= 0 && nr < m && nc >= 0 && nc < n)
                {
                    var obstacles = visited[r][c] + grid[nr][nc];

                    if (obstacles < visited[nr][nc])
                    {
                        visited[nr][nc] = obstacles;
                        queue.Enqueue((nr, nc));
                    }
                }
            }
        }

        return visited[m - 1][n - 1];
    }

    static readonly (int, int)[] moves = [(-1, 0), (0, -1), (1, 0), (0, 1)];
}