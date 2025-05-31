public class Solution
{
    public int SnakesAndLadders(int[][] board)
    {
        var n = board.Length;
        var visited = new bool[n * n];
        var linear = GetLinearBoard(board);
        var queue = new Queue<(int Cell, int Step)>();

        queue.Enqueue((0, 0));
        visited[0] = true;

        while (queue.TryDequeue(out var curr))
        {
            if (curr.Cell == linear.Length - 1)
                return curr.Step;

            var i = Math.Min(linear.Length - 1, curr.Cell + 6);
            for (; i > curr.Cell; i--)
            {
                var nextCell = linear[i];
                if (!visited[nextCell])
                {
                    queue.Enqueue((nextCell, curr.Step + 1));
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