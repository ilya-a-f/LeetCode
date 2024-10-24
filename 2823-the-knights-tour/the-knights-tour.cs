public class Solution
{
    static List<(int, int)> moves =
    [
        (-1, -2), (+1, -2), (-2, -1), (+2, -1),
        (+1, +2), (-1, +2), (+2, +1), (-2, +1),
    ];

    public int[][] TourOfKnight(int m, int n, int r, int c)
    {
        var path = new int[m][];
        for (var i = 0; i < m; ++i)
        {
            path[i] = new int[n];
            Array.Fill(path[i], -1);
        }

        var field = new List<(int, int)>[m, n];
        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            field[i, j] = new(moves.Count);

            foreach (var (y, x) in moves)
            {
                var row = i + y;
                var col = j + x;

                if (row >= 0 && row < m && col >= 0 && col < n)
                    field[i, j].Add((row, col));
            }
        }

        Dfs(0, r, c);
        return path;

        bool Dfs(int index, int i, int j)
        {
            path[i][j] = index;

            if (index == m * n - 1)
                return true;

            foreach (var (ni, nj) in field[i,j])
                if (path[ni][nj] == -1 && Dfs(index + 1, ni, nj))
                    return true;

            path[i][j] = -1;
            return false;
        }
    }
}