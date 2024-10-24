using Coord = (int y, int x);

public class Solution
{
    public int[][] TourOfKnight(int m, int n, int r, int c)
    {
        var moves = GetMoves(m, n);
        var board = GetBoard(m, n, -1);
        Search(r, c);
        return board;

        bool Search(int i, int j, int step = 0)
        {
            board[i][j] = step++;

            if (step == m * n)
                return true;

            foreach (var (ni, nj) in moves[i][j])
                if (board[ni][nj] == -1 && Search(ni, nj, step))
                    return true;

            board[i][j] = -1;
            return false;
        }
    }

    static T[][] GetBoard<T>(int m, int n, T init)
    {
        var board = new T[m][];
        for (var i = 0; i < m; ++i)
        {
            board[i] = new T[n];
            Array.Fill(board[i], init);
        }

        return board;
    }

    static Coord[] movements =
    [
        (-1, -2), (+1, -2), (-2, -1), (+2, -1),
        (+1, +2), (-1, +2), (+2, +1), (-2, +1),
    ];

    static Coord[][][] GetMoves(int m, int n)
    {
        var moves = GetBoard<Coord[]>(m, n, null);
        
        for (var i = 0; i < m; i++)        
        for (var j = 0; j < n; j++)
        {
            var list = new List<Coord>(movements.Length);

            foreach (var (y, x) in movements)
            {
                var row = i + y;
                var col = j + x;

                if (row >= 0 && row < m && col >= 0 && col < n)
                    list.Add((row, col));
            }

            moves[i][j] = list.ToArray();
        }

        foreach (var row in moves)
        foreach (ref var col in row.AsSpan())
            col = col.OrderBy(p => moves[p.y][p.x].Length).ToArray();

        return moves;
    }
}