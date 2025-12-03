public class Solution
{
    public int[][] CandyCrush(int[][] board)
    {
        var m = board.Length;
        var n = board[0].Length;
        var empty = new bool[m, n];

        while (DoCrush(board, empty))
            DoGravity(board, empty);

        return board;
    }

    public bool DoCrush(int[][] board, bool[,] empty)
    {
        Array.Clear(empty);
        var modified = false;
        var m = board.Length;
        var n = board[0].Length;

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            var cur = board[row][col];

            var top1 = Check(row - 1, col, cur);
            var top2 = Check(row - 2, col, cur);

            var bot1 = Check(row + 1, col, cur);
            var bot2 = Check(row + 2, col, cur);

            var left1 = Check(row, col - 1, cur);
            var left2 = Check(row, col - 2, cur);

            var right1 = Check(row, col + 1, cur);
            var right2 = Check(row, col + 2, cur);

            var crushed = top1 && top2 || bot1 && bot2 ||
                left1 && left2 || right1 && right2 ||
                top1 && bot1 || left1 && right1;

            empty[row, col] = cur == 0 || crushed;
            modified |= cur != 0 && crushed;
        }

        return modified;

        bool Check(int row, int col, int cur) =>
            row >= 0 && row < m &&
            col >= 0 && col < n &&
            board[row][col] == cur;
    }

    public bool DoGravity(int[][] board, bool[,] empty)
    {
        var modified = false;
        var m = board.Length;
        var n = board[0].Length;

        for (var col = 0; col < n; col++)
        {
            var bottom = m - 1;

            for (var row = bottom; row >= 0; row--)
            {
                if (empty[row, col])
                    continue;

                board[bottom][col] = board[row][col];
                modified |= bottom != row;
                bottom -= 1;
            }

            for (var row = bottom; row >= 0; row--)
            {
                board[row][col] = 0;
            }
        }

        return modified;
    }
}