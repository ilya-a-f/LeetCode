public class Solution
{
    public IList<int> ZigzagTraversal(int[][] grid)
    {
        var index = 0;
        var m = grid.Length;
        var n = grid[0].Length;
        var result = new int[(m * n + 1) / 2];

        for (var row = 0; row < m; row++)
        {
            var start = row % 2 == 0 ? 0 : n - 1;
            var delta = row % 2 == 0 ? 1 : -1;
            var end   = row % 2 == 0 ? n : -1;

            for (var col = start; col != end; col += delta)
            {
                if ((row + col) % 2 == 0)
                    result[index++] = grid[row][col];
            }
        }

        return result;
    }
}