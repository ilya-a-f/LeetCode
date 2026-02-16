public class Solution
{
    public long SumRemoteness(int[][] grid)
    {
        var total = 0L;
        var result = 0L;
        var n = grid.Length;
        var sums = new long[n * n];
        var roots = new int[n * n];
        var sizes = new int[n * n];

        for (var row = 0; row < n; row++)
        for (var col = 0; col < n; col++)
        {
            var index = row * n + col;
            sums[index] = grid[row][col];
            roots[index] = index;
            sizes[index] = 1;

            if (grid[row][col] > 0)
                total += grid[row][col];
            else
                continue;

            if (row > 0 && grid[row - 1][col] > 0)
                Union(index, index - n);

            if (col > 0 && grid[row][col - 1] > 0)
                Union(index, index - 1);
        }

        for (var i = 0; i < n * n; i++)
        {
            var root = Find(i);
            if (sums[root] > 0)
                result += total - sums[root];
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

            if (sizes[root1] > sizes[root2])
            {
                roots[root2] = root1;
                sizes[root1] += sizes[root2];
                sums[root1] += sums[root2];
            }
            else
            {
                roots[root1] = root2;
                sizes[root2] += sizes[root1];
                sums[root2] += sums[root1];
            }
        }
    }
}