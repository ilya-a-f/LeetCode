public class Solution
{
    public int MinTimeToReach(int[][] moveTimes)
    {
        var n = moveTimes.Length;
        var m = moveTimes[0].Length;

        var visited = new bool[n, m];
        visited[0, 0] = true;

        var queue = new PriorityQueue<(int Row, int Col, int Len), int>();
        queue.Enqueue((0, 0, 0), 0);

        while (queue.TryDequeue(out var position, out var curTime))
        {
            var (row, col, len) = position;

            if (row == n - 1 && col == m - 1)
                return curTime;

            foreach (var (drow, dcol) in nextMoves)
            {
                var nextRow = row + drow;
                var nextCol = col + dcol;

                if (IsValid(nextRow, nextCol, m, n) &&
                    visited[nextRow, nextCol] == false)
                {
                    visited[nextRow, nextCol] = true;
                    var moveTime = moveTimes[nextRow][nextCol];
                    var moveStep = int.IsEvenInteger(len) ? 1 : 2;
                    var nextTime = Math.Max(curTime, moveTime) + moveStep;
                    queue.Enqueue((nextRow, nextCol, len + 1), nextTime);
                }
            }
        }

        return int.MaxValue;
    }

    static bool IsValid(int row, int col, int m, int n) =>
        row >= 0 && row < n && col >= 0 && col < m;

    static (int drow, int dcol)[] nextMoves =
        [(-1, 0), (1, 0), (0, -1), (0, 1)];
}