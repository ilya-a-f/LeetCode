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
        var distances = new int[m, n];
        var dest = (destination[0], destination[1]);
        var queue = new PriorityQueue<(int Row, int Col), int>();
        queue.Enqueue((start[0], start[1]), 0);

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
            distances[i, j] = int.MaxValue;

        distances[start[0], start[1]] = 0;

        while (queue.TryDequeue(out var next, out var distance))
        {
            if (next == dest)
                return distance;

            if (distance > distances[next.Row, next.Col])
                continue;

            foreach (var (dr, dc) in Directions)
            {
                var (r, c, d) = (next.Row, next.Col, distance);

                while (IsValid(r + dr, c + dc) &&
                    maze[r + dr][c + dc] == Empty)
                {
                    r += dr;
                    c += dc;
                    d += 1;
                };

                if (distances[r, c] <= d)
                    continue;

                queue.Enqueue((r, c), d);
                distances[r, c] = d;
            }
        }

        return -1;

        bool IsValid(int row, int col) =>
            row >= 0 && row < m &&
            col >= 0 && col < n;
    }
}