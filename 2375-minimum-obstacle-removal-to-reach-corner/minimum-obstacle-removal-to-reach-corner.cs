public class Solution
{
    public int MinimumObstacles(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var result = int.MaxValue;
        var queue = new Queue<(int, int)>();
        queue.Enqueue((0, 0));
        var removed = Array.ConvertAll(grid, _ =>
            Enumerable.Repeat(int.MaxValue, n).ToArray());
        removed[0][0] = 0;

        while (queue.Any())
        {
            var (r, c) = queue.Dequeue();

            foreach (var (dr, dc) in moves)
            {
                var nr = r + dr;
                var nc = c + dc;

                if (nr >= 0 && nr < m && nc >= 0 && nc < n)
                {                   
                    if (removed[r][c] + grid[nr][nc] < removed[nr][nc])
                    {
                        removed[nr][nc] = removed[r][c] + grid[nr][nc];
                        queue.Enqueue((nr, nc));
                    }
                }
            }
        }

        return removed[m - 1][n - 1];
    }

    static readonly (int, int)[] moves = [(-1, 0), (0, -1), (1, 0), (0, 1)];
}