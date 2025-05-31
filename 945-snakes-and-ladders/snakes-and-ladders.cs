public class Solution
{
    public int SnakesAndLadders(int[][] board)
    {
        var linearBoard = GetLinearBoard(board);
        var n = board.Length;
        var steps = new int[n * n];
        var queue = new Queue<(int cell, int step)>();
        Array.Fill(steps, int.MaxValue);
        queue.Enqueue((0, 0));

        while (queue.Any())
        {
            var (cell, step) = queue.Dequeue();

            if (steps[cell] < step)
                continue;

            if (cell == steps.Length - 1)
                return step;

            for (var i = 1; i <= 6; i++)
            {
                if (cell + i >= linearBoard.Length)
                    break;

                var nextCell = linearBoard[cell + i];

                if (steps[nextCell] > step + 1)
                {
                    steps[nextCell] = step + 1;
                    queue.Enqueue((nextCell, step + 1));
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