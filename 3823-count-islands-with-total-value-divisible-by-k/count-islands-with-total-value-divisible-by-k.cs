public class Solution
{
    public int CountIslands(int[][] grid, int k)
    {
        var result = 0;
        var m = grid.Length;
        var n = grid[0].Length;
        var roots = new int[m * n];
        var sizes = new int[m * n];
        var total = new long[m * n];

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            if (grid[row][col] <= 0)
                continue;
            
            var index = row * n + col;
            total[index] = grid[row][col];
            roots[index] = index;
            sizes[index] = 1;

            if (row > 0 && grid[row - 1][col] > 0)
                Union(index, index - n);
            
            if (col > 0 && grid[row][col - 1] > 0)
                Union(index, index - 1);
        }

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            if (grid[row][col] <= 0)
                continue;
            
            var index = row * n + col;
            if (roots[index] == index &&
                total[index] % k == 0)
                result += 1;
        }

        return result;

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
            total[root1] += total[root2];
            roots[root2] = root1;
        }
    }
}