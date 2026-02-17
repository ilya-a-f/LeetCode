public class Solution
{
    const int Sea = 0;
    const int Land = 1;

    public int NumEnclaves(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var roots = new int[m * n];
        var sizes = new int[m * n];

        for (var i = 0; i < m * n; i++)
        {
            roots[i] = i;
            sizes[i] = 1;
        }

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            var index = row * n + col;

            if (row == 0 || row == m - 1 ||
                col == 0 || col == n - 1)
                Union(index, 0);

            if (grid[row][col] == Sea)
                continue;
                
            if (row > 0 && grid[row - 1][col] == Land)
                Union(index, index - n);
            
            if (col > 0 && grid[row][col - 1] == Land)
                Union(index, index - 1);
        }

        var result = 0;
        var ocean = Find(0);

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            var index = row * n + col;
            if (index != ocean &&
                index == roots[index] &&
                grid[row][col] == Land)
                result += sizes[index];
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
            
            roots[root2] = root1;
            sizes[root1] += sizes[root2];
        }
    }
}