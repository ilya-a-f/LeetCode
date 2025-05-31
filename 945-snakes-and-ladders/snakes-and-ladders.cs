public class Solution
{
    public int SnakesAndLadders(int[][] board)
    {
        var visited = new bool[board.Length * board.Length];
        var queue = new Queue<(int cell, int step)>();
        var linearBoard = GetLinearBoard(board);
        queue.Enqueue((0, 0));
        visited[0] = true;

        while (queue.TryDequeue(out var next))
        {
            var (cell, step) = next;
            if (cell == linearBoard.Length - 1)
                return step;

            for (var i = 6; i >= 1; i--)
            {
                if (cell + i < linearBoard.Length &&
                    linearBoard[cell + i] is int nextCell &&
                    !visited[nextCell])
                {
                    queue.Enqueue((nextCell, step + 1));
                    visited[nextCell] = true;
                }
            }
        }

        return -1;
    }

    public int[] GetLinearBoard(int[][] board)
    {
        var index = 0;
        var n = board.Length;
        var linear = new int[n * n];

        for (var row = n - 1; row >= 0; row--)
        {
            var direct = int.IsOddInteger(n + row);
            var start = direct ? 0 : n - 1;
            var step = direct ? 1 : -1;
            var end = direct ? n : -1;

            for (var col = start; col != end; col += step)
            {
                if (board[row][col] != -1)
                    linear[index] = board[row][col] - 1;
                else
                    linear[index] = index;

                index += 1;
            }
        }

        return linear;
    }
}