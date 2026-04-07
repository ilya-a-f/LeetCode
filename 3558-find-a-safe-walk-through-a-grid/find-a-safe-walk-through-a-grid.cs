public class Solution
{
    static readonly (int, int)[] Moves =
        [(-1, 0), (+1, 0), (0, -1), (0, +1)];

    public bool FindSafeWalk(IList<IList<int>> grid, int health)
    {
        var m = grid.Count;
        var n = grid[0].Count;
        var queue = new Queue<(int, int)>();
        var next = new Queue<(int, int)>();
        var visited = new bool[m, n];

        visited[0, 0] = true;
        health -= grid[0][0];
        queue.Enqueue((0, 0));

        while (health --> 0)
        {
            while (queue.Count > 0)
            {
                var (r, c) = queue.Dequeue();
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
                    
                    visited[row, col] = true;

                    if (grid[row][col] == 0)
                        queue.Enqueue((row, col));
                    else
                        next.Enqueue((row, col));
                }
            }

            (next, queue) = (queue, next);
        }

        return false;
    }
}