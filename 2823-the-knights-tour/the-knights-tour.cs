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


        Dfs(0, r, c);
        return path;

        bool Dfs(int index, int i, int j)
        {            
            path[i][j] = index;

            if (index == m * n - 1)
                return true;
            
            foreach (var (di, dj) in moves)
            {
                if (i + di >= 0 && i + di < m &&
                    j + dj >= 0 && j + dj < n &&
                    path[i + di][j + dj] == -1 &&
                    Dfs(index + 1, i + di, j + dj))
                    return true;
            }

            path[i][j] = -1;
            return false;
        }
    }
}