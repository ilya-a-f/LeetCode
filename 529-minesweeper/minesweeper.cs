public class Solution
{
    public static List<(int, int)> neighbors =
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

            var mines = GetMines(row, col);

            switch (board[row][col])
            {
                case 'M':
                    board[row][col] = 'X';
                    return;

                case 'B' or 'X' or >= '1' and <= '8':
                    return;
                
                case 'E' when mines == 0:
                    board[row][col] = 'B';

                    foreach (var (dr, dc) in neighbors)
                        Reveal(row + dr, col + dc);
                    
                    return;

                case 'E' when mines != 0:
                    board[row][col] = (char)(mines + '0');
                    return;
            }
        }

        int GetMines(int row, int col)
        {
            var mines = 0;

            foreach (var (dr, dc) in neighbors)
            {
                if (row + dr >= 0 && row + dr < m &&
                    col + dc >= 0 && col + dc < n &&
                    board[row + dr][col + dc] == 'M')
                    mines += 1;
            }

            return mines;
        }
    }
}