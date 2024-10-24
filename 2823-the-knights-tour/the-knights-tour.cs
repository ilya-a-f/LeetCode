using Pos = (int y, int x);

public class Solution
{
    static Dictionary<Pos, Pos[,][]> cache = new();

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

        var movements = GetMovements();
        Dfs(0, r, c);
        return board;

        bool Dfs(int index, int i, int j)
        {
            board[i][j] = index++;

            if (index == m * n)
                return true;

            foreach (var (ni, nj) in movements[i,j])
                if (board[ni][nj] == -1 &&
                    Dfs(index, ni, nj))
                    return true;

            board[i][j] = -1;
            return false;
        }

        Pos[,][] GetMovements()
        {
            var movements = new Pos[m, n][];
            for (var i = 0; i < m; i++)
            for (var j = 0; j < n; j++)
            {
                var list = new List<Pos>(moves.Length);

                foreach (var (y, x) in moves)
                {
                    var row = i + y;
                    var col = j + x;

                    if (row >= 0 && row < m && col >= 0 && col < n)
                        list.Add((row, col));
                }

                movements[i, j] = list.ToArray();
            }

            for (var i = 0; i < m; i++)
            for (var j = 0; j < n; j++)
            {
                movements[i, j] = movements[i, j]
                    .OrderBy(pos => movements[pos.y, pos.x].Length)
                    .ToArray();
            }

            return movements;
        }
    }
}