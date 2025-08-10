public class Solution
{
    public int[][] ReverseSubmatrix(int[][] grid, int x, int y, int k)
    {
        for (var i = 0; i < k / 2; i++)
        for (var c = y; c < y + k; c++)
        {
            var j = x + k - 1 - i;
            var tmp = grid[x + i][c];
            grid[x + i][c] = grid[j][c];
            grid[j][c] = tmp;
        }

        return grid;
    }
}