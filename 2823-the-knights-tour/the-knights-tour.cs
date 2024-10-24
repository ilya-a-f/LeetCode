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

        var moves = new (int, int)[]
        {
            (-1, -2), (+1, -2), (-2, -1), (+2, -1),
            (+1, +2), (-1, +2), (+2, +1), (-2, +1),
        };

        var field = new List<(int, int)>[m, n];
        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            field[i, j] = new(moves.Length);

            foreach (var (y, x) in moves)
            {
                var row = i + y;
                var col = j + x;

                if (row >= 0 && row < m && col >= 0 && col < n)
                    field[i, j].Add((row, col));
            }
        }

        Dfs(0, r, c);
        return board;

        bool Dfs(int index, int i, int j)
        {
            board[i][j] = index++;

            if (index == m * n)
                return true;

            foreach (var (ni, nj) in field[i,j])
                if (board[ni][nj] == -1 && Dfs(index, ni, nj))
                    return true;

            board[i][j] = -1;
            return false;
        }
    }
}