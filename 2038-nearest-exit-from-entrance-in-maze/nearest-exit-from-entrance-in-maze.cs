public class Solution
{
    const char Wall  = '+';
    const char Empty = '.';

    static readonly (int, int)[] Steps =
        [(-1, 0), (+1, 0), (0, -1), (0, +1)];

    public int NearestExit(char[][] maze, int[] entrance)
    {
        var m = maze.Length;
        var n = maze[0].Length;
        var visited = new bool[m, n];
        var queue = new Queue<(int, int)>();
        var entranceRow = entrance[0];
        var entranceCol = entrance[1];

        visited[entranceRow, entranceCol] = true;
        queue.Enqueue((entranceRow, entranceCol));

        for (var step = 0; queue.Count > 0; step++)
        for (var count = queue.Count; count > 0; count--)
        {
            var (r, c) = queue.Dequeue();

            foreach (var (dr, dc) in Steps)
            {
                var row = r + dr;
                var col = c + dc;

                if (row >= 0 && row < m &&
                    col >= 0 && col < n &&
                    !visited[row, col] &&
                    maze[row][col] == Empty)
                {
                    if (IsExit(row, col))
                        return step + 1;
                    else
                    {
                        queue.Enqueue((row, col));
                        visited[row, col] = true;
                    }
                }
            }
        }

        return -1;

        bool IsExit(int row, int col) =>
            (row == 0 || row == m - 1 || col == 0 || col == n - 1) &&
            (row != entranceRow || col != entranceCol);
    }
}