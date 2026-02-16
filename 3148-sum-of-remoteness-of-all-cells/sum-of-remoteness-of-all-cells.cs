public class Solution
{
    const int Blocked = -1;

    public long SumRemoteness(int[][] grid)
    {
        var n = grid.Length;
        var sums = new long[n * n];
        var roots = new int[n * n];
        var sizes = new int[n * n];
        long total = 0, result = 0;

        for (var row = 0; row < n; row++)
        for (var col = 0; col < n; col++)
        {
            var index = row * n + col;
            sums[index] = grid[row][col];
            roots[index] = index;
            sizes[index] = 1;

            if (grid[row][col] == Blocked)
                continue;

            total += grid[row][col];

            if (row > 0 && grid[row - 1][col] != Blocked)
                Union(index, index - n);

            if (col > 0 && grid[row][col - 1] != Blocked)
                Union(index, index - 1);
        }

        for (var row = 0; row < n; row++)
        for (var col = 0; col < n; col++)
        {
            if (grid[row][col] == Blocked)
                continue;

            var index = row * n + col;
            result += total - sums[Find(index)];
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
                sums[root1] += sums[root2];
                sizes[root1] += sizes[root2];
            }
            else
            {
                roots[root1] = root2;
                sums[root2] += sums[root1];
                sizes[root2] += sizes[root1];
            }
        }
    }
}