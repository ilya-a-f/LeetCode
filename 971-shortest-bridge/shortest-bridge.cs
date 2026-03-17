public class Solution
{
    const int Land = 1;
    const int Water = 0;

    static readonly (int, int)[] Steps =
        [(-1, 0), (+1, 0), (0, -1), (0, +1)];

    public int ShortestBridge(int[][] grid)
    {
        var n = grid.Length;
        var visited = new bool[n, n];
        var queue = new Queue<(int, int)>();

        FindFirstIsland();
        return FindBridge();

        void FindFirstIsland()
        {
            for (var i = 0; i < n; i++)
            for (var j = 0; j < n; j++)
            {
                if (grid[i][j] == Land)
                {
                    EnqueueIsland(i, j);
                    return;
                }
            }

            throw new Exception("Invalid input");
        }

        void EnqueueIsland(int i, int j)
        {
            var stack = new Stack<(int, int)>();
            visited[i, j] = true;
            queue.Enqueue((i, j));
            stack.Push((i, j));

            while (stack.TryPop(out var next))
            {
                var (row, col) = next;

                foreach (var (dr, dc) in Steps)
                {
                    var nr = row + dr;
                    var nc = col + dc;

                    if (nr >= 0 && nr < n &&
                        nc >= 0 && nc < n &&
                        !visited[nr, nc] &&
                        grid[nr][nc] == Land)
                    {
                        visited[nr, nc] = true;
                        queue.Enqueue((nr, nc));
                        stack.Push((nr, nc));
                    }
                }
            }    
        }

        int FindBridge()
        {
            for (var distance = 0; queue.Count > 0; distance++)
            for (var count = queue.Count; count > 0; count--)
            {
                var (row, col) = queue.Dequeue();

                foreach (var (dr, dc) in Steps)
                {
                    var nr = row + dr;
                    var nc = col + dc;

                    if (nr >= 0 && nr < n &&
                        nc >= 0 && nc < n &&
                        !visited[nr, nc])
                    {
                        if (grid[nr][nc] == Land)
                            return distance;

                        visited[nr, nc] = true;
                        queue.Enqueue((nr, nc));
                    }
                }
            }

            throw new Exception("Invalid input");
        }
    }
}