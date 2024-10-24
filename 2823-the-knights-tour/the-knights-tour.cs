using Coord = (int y, int x);

public class Solution
{
    public int[][] TourOfKnight(int m, int n, int r, int c)
    {
        var board = InitBoard(m, n, -1);
        var moves = InitMoves(m, n);
        Search(r, c, step: 0);
        return board;

        bool Search(int i, int j, int step)
        {
            board[i][j] = step++;

            if (step == m * n)
                return true;

            foreach (var (ni, nj) in moves[i][j])
                if (board[ni][nj] == -1 &&
                    Search(ni, nj, step))
                        return true;

            board[i][j] = -1;
            return false;
        }
    }

    static T[][] InitBoard<T>(int m, int n, T init = default)
    {
        var board = new T[m][];

        foreach (ref var row in board.AsSpan())
            row = new T[n];

        foreach (var row in board)
            Array.Fill(row, init);

        return board;
    }

    static Coord[][][] InitMoves(int m, int n)
    {
        var moves = InitBoard<Coord[]>(m, n);
        
        for (var i = 0; i < m; i++)        
        for (var j = 0; j < n; j++)
        {
            var list = new List<Coord>();

            foreach (var (y, x) in movements)
                if (IsValid(i + y, j + x, m, n))
                    list.Add((i + y, j + x));

            moves[i][j] = list.ToArray();
        }

        foreach (var row in moves)
            foreach (var col in row)
                Array.Sort(col, (a, b) =>
                    moves[a.y][a.x].Length -
                        moves[b.y][b.x].Length);

        return moves;
    }

    static bool IsValid(int i, int j, int m, int n) =>
        i >= 0 && i < m && j >= 0 && j < n;

    static Coord[] movements =
    [
        (-1, -2), (+1, -2), (-2, -1), (+2, -1),
        (+1, +2), (-1, +2), (+2, +1), (-2, +1),
    ];
}