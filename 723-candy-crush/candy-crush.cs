public class Solution
{
    public int[][] CandyCrush(int[][] board)
    {
        var m = board.Length;
        var n = board[0].Length;
        var crush = new bool[m, n];

        do
        {
            board = Crush(board);
        }
        while(Gravity(board));

        return board;
    }

    public int[][] Crush(int[][] oldBoard)
    {
        var m = oldBoard.Length;
        var n = oldBoard[0].Length;
        var newBoard = new int[m][];

        for (var row = 0; row < m; row++)
        {
            newBoard[row] = new int[n];

            for (var col = 0; col < n; col++)
            {
                var curr = oldBoard[row][col];

                var top1 = row - 1 >= 0 && oldBoard[row - 1][col] == curr;
                var top2 = row - 2 >= 0 && oldBoard[row - 2][col] == curr;

                var bot1 = row + 1 < m  && oldBoard[row + 1][col] == curr;
                var bot2 = row + 2 < m  && oldBoard[row + 2][col] == curr;

                var left1 = col - 1 >= 0 && oldBoard[row][col - 1] == curr;
                var left2 = col - 2 >= 0 && oldBoard[row][col - 2] == curr;

                var right1 = col + 1 < n && oldBoard[row][col + 1] == curr;
                var right2 = col + 2 < n && oldBoard[row][col + 2] == curr;

                var crush = top1 && top2 || top1 && bot1 || bot1 && bot2 ||
                    left1 && left2 || left1 && right1 || right1 && right2;

                newBoard[row][col] = crush ? 0 : oldBoard[row][col];
            }
        }

        return newBoard;
    }

    public bool Gravity(int[][] board)
    {
        var modified = false;
        var m = board.Length;
        var n = board[0].Length;

        for (var col = 0; col < n; col++)
        {
            var bottom = m - 1;

            while (bottom >= 0 && board[bottom][col] != 0)
            {
                bottom -= 1;
            }

            for (var row = bottom; row >= 0; row--)
            {
                if (board[row][col] != 0)
                {
                    ref var bot = ref board[bottom][col];
                    ref var top = ref board[row][col];
                    (top, bot) = (bot, top);
                    modified |= true;
                    bottom -= 1;
                }
            }
        }

        return modified;
    }
}