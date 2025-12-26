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
        Reveal(click[0], click[1]);
        return board;

        void Reveal(int row, int col)
        {
            if (row < 0 || row >= m ||
                col < 0 || col >= n)
                return;

            switch (board[row][col])
            {
                // revealed square
                case 'B' or 'X':
                case >= '1' and <= '8':
                    break;

                // unrevealed mine
                case 'M':
                    board[row][col] = 'X';
                    break;

                // unrevealed empty square with adjacent mines
                case 'E' when HaveNearMines(row, col, out var mines):
                    board[row][col] = (char)(mines + '0');
                    break;

                // unrevealed empty square without adjacent mines
                case 'E':
                    board[row][col] = 'B';

                    foreach (var (dr, dc) in Neighbors)
                        Reveal(row + dr, col + dc);

                    break;

                default:
                    throw new Exception("Invalid input");
            }
        }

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