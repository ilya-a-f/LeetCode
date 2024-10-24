public class Solution
{
    static List<(int, int)> movements =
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

        var moves = new List<(int, int)>[m, n];
        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            moves[i, j] = new(movements.Count);

            foreach (var (y, x) in movements)
            {
                var row = i + y;
                var col = j + x;

                if (row >= 0 && row < m && col >= 0 && col < n)
                    moves[i, j].Add((row, col));
            }
        }

        Dfs(0, r, c);
        return board;

        bool Dfs(int index, int i, int j)
        {
            board[i][j] = index++;

            if (index == m * n)
                return true;

            foreach (var (ni, nj) in moves[i,j])
                if (board[ni][nj] == -1 && Dfs(index, ni, nj))
                    return true;

            board[i][j] = -1;
            return false;
        }
    }
}