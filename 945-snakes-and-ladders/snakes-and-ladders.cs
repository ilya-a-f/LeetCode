public class Solution
{
    public int SnakesAndLadders(int[][] board)
    {
        var linearBoard = board
            .Reverse()
            .SelectMany((row, i) => i % 2 == 0 ? row : row.Reverse())
            .Select((cell, i) => cell == -1 ? i : cell - 1)
            .ToArray();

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

        return steps[^1] != int.MaxValue ? steps[^1] : -1;
    }
}