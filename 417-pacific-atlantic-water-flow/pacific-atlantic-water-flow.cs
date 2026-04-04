public class Solution
{
    public IList<IList<int>> PacificAtlantic(int[][] heights)
    {
        var m = heights.Length;
        var n = heights[0].Length;
        var result = new List<IList<int>>();
        var isPacific = Mark(row: 0, col: 0);
        var isAtlantic = Mark(row: m - 1, col: n - 1);

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            if (isPacific[i, j] && isAtlantic[i, j])
                result.Add([i, j]);
        }

        return result;

        bool[,] Mark(int row, int col)
        {
            var visited = new bool[m, n];

            for (var c = 0; c < n; c++)
                Dfs(row, c, int.MinValue);

            for (var r = 0; r < m; r++)
                Dfs(r, col, int.MinValue);

            return visited;

            void Dfs(int r, int c, int prev)
            {
                if (r < 0 || r >= m ||
                    c < 0 || c >= n ||
                    visited[r, c])
                    return;

                if (heights[r][c] < prev)
                    return;

                visited[r, c] = true;

                Dfs(r - 1, c, heights[r][c]);
                Dfs(r + 1, c, heights[r][c]);
                Dfs(r, c - 1, heights[r][c]);
                Dfs(r, c + 1, heights[r][c]);
            }
        }
    }
}