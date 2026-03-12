public class Solution
{
    const int Gate = 0;
    const int Wall = -1;
    const int Room = int.MaxValue;

    static readonly (int, int)[] Steps =
        [(-1, 0), (+1, 0), (0, -1), (0, +1)];

    public void WallsAndGates(int[][] rooms)
    {
        var m = rooms.Length;
        var n = rooms[0].Length;
        var queue = new Queue<(int, int)>();

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            if (rooms[i][j] == Gate)
                queue.Enqueue((i, j));
        }

        while (queue.Count > 0)
        {
            var (r, c) = queue.Dequeue();
            var distance = rooms[r][c] + 1;

            foreach (var (dr, dc) in Steps)
            {
                var row = r + dr;
                var col = c + dc;

                if (row >= 0 && row < m &&
                    col >= 0 && col < n &&
                    rooms[row][col] == Room)
                {
                    queue.Enqueue((row, col));
                    rooms[row][col] = distance;
                }
            }
        }
    }
}