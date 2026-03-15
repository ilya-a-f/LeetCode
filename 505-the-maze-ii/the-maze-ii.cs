public class Solution
{
    const int Wall = 1;
    const int Empty = 0;

    static readonly (int, int)[] Directions =
        [(-1, 0), (+1, 0), (0, -1), (0, +1)];

    public int ShortestDistance(int[][] maze, int[] start, int[] destination)
    {
        var m = maze.Length;
        var n = maze[0].Length;

        // Flat 1D layout (row * n + col): eliminates nested init loop via Array.Fill
        // and reduces 2D bounds-check overhead on every distances read/write
        var distances = new int[m * n];
        Array.Fill(distances, int.MaxValue);

        // Closed-set: marks nodes permanently settled by Dijkstra
        // replaces the stale lazy-deletion check (distance > distances[...])
        var visited = new bool[m * n];

        var dest = (destination[0], destination[1]);
        var queue = new PriorityQueue<(int Row, int Col), int>();

        distances[start[0] * n + start[1]] = 0;
        queue.Enqueue((start[0], start[1]), 0);

        while (queue.TryDequeue(out var next, out var distance))
        {
            if (next == dest)
                return distance;

            var nextIdx = next.Row * n + next.Col;

            // First dequeue of a node in a min-heap is always its optimal distance;
            // any later dequeue for the same node is stale — skip it
            if (visited[nextIdx])
                continue;
            visited[nextIdx] = true;

            foreach (var (dr, dc) in Directions)
            {
                var (r, c, d) = (next.Row, next.Col, distance);

                while (r + dr is int nr && c + dc is int nc &&
                    IsValid(nr, nc) && maze[nr][nc] == Empty)
                    (r, c, d) = (nr, nc, d + 1);

                var idx = r * n + c;

                // Guard enqueue: skip finalized nodes and non-improving distances
                // The visited check here avoids pushing already-settled cells back into the PQ
                if (visited[idx] || distances[idx] <= d)
                    continue;

                distances[idx] = d;
                queue.Enqueue((r, c), d);
            }
        }

        return -1;

        bool IsValid(int row, int col) =>
            row >= 0 && row < m &&
            col >= 0 && col < n;
    }
}