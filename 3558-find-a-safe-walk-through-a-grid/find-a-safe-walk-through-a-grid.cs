public class Solution
{
    static readonly (int, int)[] Moves =
        [(-1, 0), (+1, 0), (0, -1), (0, +1)];

    public bool FindSafeWalk(IList<IList<int>> grid, int health)
    {
        var initialHealth = health - grid[0][0];
        if (initialHealth <= 0)
            return false;

        var m = grid.Count;
        var n = grid[0].Count;
        var visited = new int[m, n];
        var queue = new Queue<(int, int, int)>();
        queue.Enqueue((0, 0, initialHealth));
        visited[0, 0] = initialHealth;

        while (queue.TryDequeue(out var next))
        {
            var (r, c, h) = next;
            if (r == m - 1 && c == n - 1)
                   return true;

            foreach (var (dr, dc) in Moves)
            {
                var row = r + dr;
                var col = c + dc;

                if (row < 0 || row >= m ||
                    col < 0 || col >= n)
                    continue;

                var nextHealth = h - grid[row][col];

                if (nextHealth > 0 && visited[row, col] < nextHealth)
                {
                    visited[row, col] = nextHealth;
                    queue.Enqueue((row, col, nextHealth));
                }
            }
        }

        return false;
    }
}