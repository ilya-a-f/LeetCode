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

        for (var distance = 0; queue.Count > 0; distance++)
        for (var count = queue.Count; count > 0; count--)
        {
            var (row, col) = queue.Dequeue();

            foreach (var (dr, dc) in Steps)
            {
                if (row + dr is int nr &&
                    col + dc is int nc &&
                    nr >= 0 && nr < n &&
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

        return int.MaxValue;

        void FindFirstIsland()
        {
            for (var i = 0; i < n; i++)
            for (var j = 0; j < n; j++)
            {
                if (grid[i][j] == Land)
                {
                    FillQueueFromIsland(i, j);
                    return;
                }
            }    
        }

        void FillQueueFromIsland(int row, int col)
        {
            if (row < 0 || row >= n ||
                col < 0 || col >= n ||
                grid[row][col] == Water ||
                visited[row, col])
                return;

            queue.Enqueue((row, col));
            visited[row, col] = true;

            foreach (var (dr, dc) in Steps)
                FillQueueFromIsland(row + dr, col + dc);
        }
    }
}