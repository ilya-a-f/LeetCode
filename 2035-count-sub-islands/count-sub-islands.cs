public class Solution
{
    public int CountSubIslands(int[][] grid1, int[][] grid2)
    {
        var result = 0;
        var m = grid1.Length;
        var n = grid1[0].Length;
        var visited = new bool[m, n];

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            if (!visited[i, j] && grid2[i][j] == 1 && IsSubIsland(i, j))
                result += 1;
        }

        return result;

        bool IsSubIsland(int i, int j)
        {
            if (i < 0 || i == m || j < 0 || j == n)
                return true;

            if (grid2[i][j] == 0 || visited[i, j])
                return true;

            if (grid1[i][j] == 0)
                return false;

            visited[i, j] = true;

            return IsSubIsland(i - 1, j) &
                   IsSubIsland(i + 1, j) &
                   IsSubIsland(i, j - 1) &
                   IsSubIsland(i, j + 1);
        }
    }
}