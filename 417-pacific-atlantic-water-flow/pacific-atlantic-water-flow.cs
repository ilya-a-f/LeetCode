using Coords = System.Collections.Generic.IList<int>;

public class Solution
{
    static readonly IEqualityComparer<Coords> coordsComparer =
        EqualityComparer<Coords>.Create(
            (a, b) => a[0] == b[0] && a[1] == b[1],
            a => HashCode.Combine(a[0], a[1]));

    public IList<IList<int>> PacificAtlantic(int[][] heights)
    {
        var m = heights.Length;
        var n = heights[0].Length;
        var isPacific = Mark(0, 0);
        var isAtlantic = Mark(m - 1, n - 1);
        var result = isPacific.Intersect(isAtlantic, coordsComparer);
        return result.ToList();

        HashSet<Coords> Mark(int row, int col)
        {
            var marked = new HashSet<Coords>(coordsComparer);
            var visited = new bool[m, n];

            for (var c = 0; c < n; c++)
                Dfs(row, c, int.MinValue);
            
            for (var r = 0; r < m; r++)
                Dfs(r, col, int.MinValue);

            return marked;

            void Dfs(int r, int c, int prev)
            {
                if (r < 0 || r >= m ||
                    c < 0 || c >= n ||
                    visited[r, c])
                    return;

                if (heights[r][c] < prev)
                    return;

                marked.Add([r, c]);
                visited[r, c] = true;

                Dfs(r - 1, c, heights[r][c]);
                Dfs(r + 1, c, heights[r][c]);
                Dfs(r, c - 1, heights[r][c]);
                Dfs(r, c + 1, heights[r][c]);
            }
        }
    }
}