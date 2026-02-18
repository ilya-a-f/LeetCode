public class Solution
{
    const int Land = 0;
    const int Water = 1;

    public int ClosedIsland(int[][] grid)
    {
        var rows = grid.Length;
        var cols = grid[0].Length;
        var roots = new int[rows * cols];
        var sizes = new int[rows * cols];

        for (var row = 0; row < rows; row++)
        for (var col = 0; col < cols; col++)
        {
            if (grid[row][col] == Water)
                continue;
            
            var index = row * cols + col;
            roots[index] = index;
            sizes[index] = 1;

            if (row > 0 && grid[row - 1][col] == Land)
                Union(index, index - cols);
            
            if (col > 0 && grid[row][col - 1] == Land)
                Union(index, index - 1);
            
            if (IsBorder(row, col))
                Union(index, 0);
        }

        var result = 0;
        var border = Find(0);

        for (var row = 0; row < rows; row++)
        for (var col = 0; col < cols; col++)
        {
            if (grid[row][col] == Water)
                continue;

            var index = row * cols + col;
            if (roots[index] == index &&
                Find(index) != border)
                result += 1;
        }

        return result;

        bool IsBorder(int row, int col) =>
            row == 0 || row == rows - 1 ||
            col == 0 || col == cols - 1;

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
            
            roots[root2] = root1;
            sizes[root1] += sizes[root2];
            return true;
        }
    }
}