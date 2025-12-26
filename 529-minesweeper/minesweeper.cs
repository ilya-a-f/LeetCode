public class Solution
{
    static (int, int)[] Neighbors =
    [
        (-1, -1), (-1, 0), (-1, +1),
        ( 0, -1),          ( 0, +1),
        (+1, -1), (+1, 0), (+1, +1),
    ];

    public char[][] UpdateBoard(char[][] board, int[] click)
    {
        var m = board.Length;
        var n = board[0].Length;
        var visited = new HashSet<(int, int)>();
        var queue = new Queue<(int, int)>();
        queue.Enqueue((click[0], click[1]));
        visited.Add((click[0], click[1]));

        while (queue.Count > 0)
        {
            var (row, col) = queue.Dequeue();

            switch (board[row][col])
            {
                case 'M':
                    board[row][col] = 'X';
                    break;

                case 'B' or 'X' or >= '1' and <= '8':
                    break;

                case 'E' when HaveNearMines(row, col, out var mines):
                    board[row][col] = (char)(mines + '0');
                    break;

                case 'E':
                    board[row][col] = 'B';

                    foreach (var (dr, dc) in Neighbors)
                    {
                        if (row + dr >= 0 && row + dr < m &&
                            col + dc >= 0 && col + dc < n &&
                            visited.Add((row + dr, col + dc)))
                            queue.Enqueue((row + dr, col + dc));
                    }

                    break;
            }
        }

        return board;

        bool HaveNearMines(int row, int col, out int mines)
        {
            mines = 0;

            foreach (var (dr, dc) in Neighbors)
            {
                if (row + dr >= 0 && row + dr < m &&
                    col + dc >= 0 && col + dc < n &&
                    board[row + dr][col + dc] == 'M')
                    mines += 1;
            }

            return mines > 0;
        }
    }
}