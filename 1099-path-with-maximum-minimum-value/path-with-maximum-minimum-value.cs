public class Solution
{
    public int MaximumMinimumPath(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;

        var left = 0;
        var right = Math.Min(grid[0][0], grid[m - 1][n - 1]);

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (!CheckScore(mid))
                right = mid - 1;
            else
                left = mid + 1;
        }

        return right;

        bool CheckScore(int score)
        {
            if (score > grid[m - 1][n - 1] ||
                score > grid[0][0])
                return false;

            var uf = new UnionFind(m * n);

            for (var i = 0; i < m; i++)
            for (var j = 0; j < n; j++)
            {
                if (grid[i][j] < score)
                    continue;

                var index = i * n + j;

                if (i > 0 && grid[i - 1][j] >= score)
                    uf.Union(index, index - n);

                if (j > 0 && grid[i][j - 1] >= score)
                    uf.Union(index, index - 1);
            }

            return uf.Find(0) == uf.Find(m * n - 1);
        }
    }
}

public class UnionFind
{
    private int[] roots;
    private int[] sizes;

    public UnionFind(int n)
    {
        roots = new int[n];
        sizes = new int[n];

        for (var i = 0; i < n; i++)
        {
            roots[i] = i;
            sizes[i] = 1;
        }
    }

    public int Find(int x)
    {
        if (roots[x] != x)
            roots[x] = Find(roots[x]);

        return roots[x];
    }

    public void Union(int x1, int x2)
    {
        var root1 = Find(x1);
        var root2 = Find(x2);

        if (root1 == root2)
            return;

        if (sizes[root1] < sizes[root2])
            (root1, root2) = (root2, root1);

        sizes[root1] += sizes[root2];
        roots[root2] = root1;
    }
}