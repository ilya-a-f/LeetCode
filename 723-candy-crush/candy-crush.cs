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
            var curr = board[row][col];

            var top1 = row - 1 >= 0 && board[row - 1][col] == curr;
            var top2 = row - 2 >= 0 && board[row - 2][col] == curr;

            var bot1 = row + 1 < m  && board[row + 1][col] == curr;
            var bot2 = row + 2 < m  && board[row + 2][col] == curr;

            var left1 = col - 1 >= 0 && board[row][col - 1] == curr;
            var left2 = col - 2 >= 0 && board[row][col - 2] == curr;

            var right1 = col + 1 < n && board[row][col + 1] == curr;
            var right2 = col + 2 < n && board[row][col + 2] == curr;

            var crushed = top1 && top2 || top1 && bot1 || bot1 && bot2 ||
                left1 && left2 || left1 && right1 || right1 && right2;

            modified |= curr != 0 && crushed;
            empty[row, col] = curr == 0 || crushed;
        }

        return modified;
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