using Coord = (int y, int x);

public class Solution
{
    public int[][] TourOfKnight(int m, int n, int r, int c)
    {
        var movements = GetMovements(m, n);
        var board = GetBoard(m, n);
        Search(step: 0, r, c);
        return board;

        bool Search(int step, int i, int j)
        {
            board[i][j] = step++;

            if (step == m * n)
                return true;

            foreach (var (ni, nj) in movements[i,j])
                if (board[ni][nj] == -1 &&
                    Search(step, ni, nj))
                    return true;

            board[i][j] = -1;
            return false;
        }
    }

    static int[][] GetBoard(int m, int n)
    {
        var board = new int[m][];
        for (var i = 0; i < m; ++i)
        {
            board[i] = new int[n];
            Array.Fill(board[i], -1);
        }

        return board;
    }

    static Coord[] moves =
    [
        (-1, -2), (+1, -2), (-2, -1), (+2, -1),
        (+1, +2), (-1, +2), (+2, +1), (-2, +1),
    ];

    static Coord[,][] GetMovements(int m, int n)
        {
            var movements = new Coord[m, n][];
            for (var i = 0; i < m; i++)
            for (var j = 0; j < n; j++)
            {
                var list = new List<Coord>(moves.Length);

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