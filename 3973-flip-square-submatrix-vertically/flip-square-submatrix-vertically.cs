public class Solution
{
    public int[][] ReverseSubmatrix(int[][] grid, int x, int y, int k)
    {
        for (var i = 0; i < k / 2; i++)
        for (var c = y; c < k + y; c++)
        {
            var j = k - 1 - i;
            ref var val1 = ref grid[x + i][c];
            ref var val2 = ref grid[x + j][c];
            (val1, val2) = (val2, val1);
        }

        return grid;
    }
}