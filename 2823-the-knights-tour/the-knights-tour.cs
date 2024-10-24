using Pos = (int y, int x);

public class Solution
{
    static Pos[] moves =
    [
        (-1, -2), (+1, -2), (-2, -1), (+2, -1),
        (+1, +2), (-1, +2), (+2, +1), (-2, +1),
    ];

    public int[][] TourOfKnight(int m, int n, int r, int c)
    {
        var board = new int[m][];
        for (var i = 0; i < m; ++i)
        {
            board[i] = new int[n];
            Array.Fill(board[i], -1);
        }

        Dfs(0, r, c);
        return board;

        bool Dfs(int index, int i, int j)
        {
            board[i][j] = index++;

            if (index == m * n)
                return true;

            foreach (var (di, dj) in moves)
            {
                var (ni, nj) = (i + di, j + dj);

                if (IsValid(ni, nj) &&
                    board[ni][nj] == -1 &&
                    Dfs(index, ni, nj))
                    return true;
            }

            board[i][j] = -1;
            return false;
        }

        bool IsValid(int row, int col) =>
            row >= 0 && row < m && col >= 0 && col < n;
    }
}