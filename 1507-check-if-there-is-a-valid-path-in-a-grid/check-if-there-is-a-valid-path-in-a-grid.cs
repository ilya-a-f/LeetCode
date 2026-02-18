public class Solution
{
    public bool HasValidPath(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var roots = new int[m * n];
        var sizes = new int[m * n];

        for (var r = 0; r < m; r++)
        for (var c = 0; c < n; c++)
        {
            var index = r * n + c;
            roots[index] = index;
            sizes[index] = 1;

            if (r > 0 && HasTop(grid[r][c]) && HasBottom(grid[r - 1][c]))
                Union(index, index - n);

            if (c > 0 && HasLeft(grid[r][c]) && HasRight(grid[r][c - 1]))
                Union(index, index - 1);
        }

        return Find(0) == Find(m * n - 1);

        int Find(int x)
        {
            if (roots[x] != x)
                roots[x] = Find(roots[x]);
            
            return roots[x];
        }

        void Union(int x1, int x2)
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

        static bool HasTop(int x) => x == 2 || x == 5 || x == 6;
        static bool HasLeft(int x) => x == 1 || x == 3 || x == 5;
        static bool HasRight(int x) => x == 1 || x == 4 || x == 6;
        static bool HasBottom(int x) => x == 2 || x == 3 || x == 4;        
    }
}