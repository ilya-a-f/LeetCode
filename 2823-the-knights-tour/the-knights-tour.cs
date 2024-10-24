using Coord = (int row, int col);

public class Solution
{
    const int Empty = -1;

    public int[][] TourOfKnight(int m, int n, int r, int c)
    {
        var board = InitBoard(m, n, Empty);
        var moves = InitMoves(m, n);
        Search(r, c, step: 0);
        return board;

        bool Search(int row, int col, int step)
        {
            board[row][col] = step++;

            if (step == m * n)
                return true;

            foreach (var (nr, nc) in moves[row][col])
                if (board[nr][nc] == Empty &&
                    Search(nr, nc, step))
                        return true;

            board[row][col] = Empty;
            return false;
        }
    }

    static T[][] InitBoard<T>(int m, int n, T val = default)
    {
        var board = new T[m][];

        for (var row = 0; row < m; row++)
        {
            board[row] = new T[n];
            Array.Fill(board[row], val);
        }

        return board;
    }

    static Coord[][][] InitMoves(int m, int n)
    {
        var moves = InitBoard<Coord[]>(m, n);

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            var list = new List<Coord>();

            foreach (var (mr, mc) in movements)
                if (IsValid(row + mr, col + mc))
                    list.Add((row + mr, col + mc));

            moves[row][col] = list.ToArray();
        }

        foreach (var row in moves)
            foreach (var col in row)
                Array.Sort(col, (a, b) =>
                    moves[a.row][a.col].Length -
                        moves[b.row][b.col].Length);

        return moves;

        bool IsValid(int row, int col) =>
            row >= 0 && row < m && col >= 0 && col < n;
    }

    static Coord[] movements =
    [
        (-1, -2), (+1, -2), (-2, -1), (+2, -1),
        (+1, +2), (-1, +2), (+2, +1), (-2, +1),
    ];
}