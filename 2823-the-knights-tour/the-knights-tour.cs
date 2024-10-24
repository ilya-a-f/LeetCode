public class Solution
{
    static IReadOnlyList<(int, int)> moves =
    [
        (-1, -2), (+1, -2), (-2, -1), (+2, -1),
        (+1, +2), (-1, +2), (+2, +1), (-2, +1),
    ];

    public int[][] TourOfKnight(int m, int n, int r, int c)
    {
        var path = new int[m][];

        foreach (ref var row in path.AsSpan())
            row = [..Enumerable.Repeat(-1, n)];

        Dfs(0, r, c);
        return path;

        bool Dfs(int index, int i, int j)
        {                  
            if (index == m * n)
                return true;

            if (i < 0 || i >= m || j < 0 || j >= n)
                return false;
            
            if (path[i][j] != -1)
                return false;

            path[i][j] = index;
            
            foreach (var (di, dj) in moves)
                if (Dfs(index + 1, i + di, j + dj))
                    return true;

            path[i][j] = -1;
            return false;
        }
    }
}