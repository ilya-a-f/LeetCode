public class Solution
{
    static readonly (int, int)[] Moves =
        [(-1, 0), (+1, 0), (0, -1), (0, +1)];

    public bool FindSafeWalk(IList<IList<int>> grid, int health)
    {
        var m = grid.Count;
        var n = grid[0].Count;
        var visited = new bool[m, n];
        var next = new Queue<(int, int)>();
        var current = new Queue<(int, int)>();

        visited[0, 0] = true;
        health -= grid[0][0];
        next.Enqueue((0, 0));

        while (health --> 0 && next.Count > 0)
        {
            (next, current) = (current, next);

            while (current.Count > 0)
            {
                var (r, c) = current.Dequeue();
                if (r == m - 1 && c == n - 1)
                   return true;

                foreach (var (dr, dc) in Moves)
                {
                    var row = r + dr;
                    var col = c + dc;

                    if (row < 0 || row >= m ||
                        col < 0 || col >= n ||
                        visited[row, col])
                        continue;

                    var queue = grid[row][col] switch
                    {
                        0 => current,
                        1 => next,
                    };

                    queue.Enqueue((row, col));
                    visited[row, col] = true;
                }
            }
        }

        return false;
    }
}