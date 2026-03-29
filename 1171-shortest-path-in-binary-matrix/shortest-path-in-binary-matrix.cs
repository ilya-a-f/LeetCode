public class Solution
{
    public int ShortestPathBinaryMatrix(int[][] grid)
    {
        var n = grid.Length;
        if (grid[0][0] == 1 || grid[n - 1][n - 1] == 1)
            return -1;

        var queue = new Queue<(int, int)>();
        var visited = new bool[n, n];
        queue.Enqueue((0, 0));
        visited[0, 0] = true;

        for (var length = 1; queue.Count > 0; length++)
        for (var count = queue.Count; count > 0; count--)
        {
            var (r, c) = queue.Dequeue();
            if (r == n - 1 && c == n - 1)
                return length;

            for (var dr = -1; dr <= +1; dr++)
            for (var dc = -1; dc <= +1; dc++)
            {
                var row = r + dr;
                var col = c + dc;

                if (row < 0 || row >= n ||
                    col < 0 || col >= n ||
                    grid[row][col] == 1 ||
                    visited[row, col])
                    continue;

                if (row == n - 1 && col == n - 1)
                    return length + 1;

                queue.Enqueue((row, col));
                visited[row, col] = true;
            }
        }

        return -1;
    }
}