public class Solution
{
    public int[][] TourOfKnight(int m, int n, int r, int c)
    {
        var board = new int[m][];
        for (var i = 0; i < m; ++i)
        {
            board[i] = new int[n];
            Array.Fill(board[i], -1);
        }

        if (!this.Visit(board, m, n, r, c, 0))
        {
            board[r][c] = 0;
        }

        return board;
    }

    private bool Visit(int[][] board, int m, int n, int i, int j, int step)
    {
        if (step == m * n)
        {
            return true;
        }

        if (i < 0 || j < 0 || i >= m || j >= n || board[i][j] >= 0)
        {
            return false;
        }

        board[i][j] = step;

        if (this.Visit(board, m, n, i + 1, j + 2, step + 1) ||
            this.Visit(board, m, n, i + 2, j + 1, step + 1) ||
            this.Visit(board, m, n, i - 1, j - 2, step + 1) ||
            this.Visit(board, m, n, i - 2, j - 1, step + 1) ||
            this.Visit(board, m, n, i + 1, j - 2, step + 1) ||
            this.Visit(board, m, n, i + 2, j - 1, step + 1) ||
            this.Visit(board, m, n, i - 1, j + 2, step + 1) ||
            this.Visit(board, m, n, i - 2, j + 1, step + 1))
        {
            return true;
        }

        board[i][j] = -1;

        return false;
    }
}