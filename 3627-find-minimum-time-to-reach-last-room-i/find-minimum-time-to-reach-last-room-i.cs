record struct Position(int Row, int Col);

public class Solution
{
    public int MinTimeToReach(int[][] moveTimes)
    {
        var n = moveTimes.Length;
        var m = moveTimes[0].Length;

        var visited = new bool[n, m];
        visited[0, 0] = true;

        var queue = new PriorityQueue<Position, int>();
        queue.Enqueue(new (0, 0), 0);

        while (queue.TryDequeue(out var position, out var time))
        {
            var (row, col) = position;

            if (row == n - 1 && col == m - 1)
                return time;

            foreach (var (drow, dcol) in nextMoves)
            {
                var nextRow = row + drow;
                var nextCol = col + dcol;

                if (IsValid(nextRow, nextCol, m, n) &&
                    visited[nextRow, nextCol] != true)
                {
                    visited[nextRow, nextCol] = true;
                    var moveTime = moveTimes[nextRow][nextCol];
                    var nextTime = Math.Max(time, moveTime) + 1;
                    queue.Enqueue(new (nextRow, nextCol), nextTime);
                }
            }                    
        }

        throw new("Unreachable code");
    }

    static bool IsValid(int row, int col, int m, int n) =>
        row >= 0 && row < n && col >= 0 && col < m;

    static (int drow, int dcol)[] nextMoves =
        [(-1, 0), (1, 0), (0, -1), (0, 1)];
}