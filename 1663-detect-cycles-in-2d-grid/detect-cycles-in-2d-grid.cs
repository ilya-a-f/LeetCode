public class Solution
{
    public bool ContainsCycle(char[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var roots = new int[m * n];
        var sizes = new int[m * n];

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            var index = row * n + col;
            roots[index] = index;
            sizes[index] = 1;

            if (row > 0 &&
                grid[row][col] == grid[row - 1][col] &&
                !Union(index, index - n))
                return true;

            if (col > 0 &&
                grid[row][col] == grid[row][col - 1] &&
                !Union(index, index - 1))
                return true;
        }

        return false;

        int Find(int x)
        {
            if (roots[x] != x)
                roots[x] = Find(roots[x]);
            
            return roots[x];
        }

        bool Union(int x1, int x2)
        {
            var root1 = Find(x1);
            var root2 = Find(x2);

            if (root1 == root2)
                return false;
            
            if (sizes[root1] < sizes[root2])
                (root1, root2) = (root2, root1);
            
            sizes[root1] += sizes[root2];
            roots[root2] = root1;
            return true;
        }
    }
}