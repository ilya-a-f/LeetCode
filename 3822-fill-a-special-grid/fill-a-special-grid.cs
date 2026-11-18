public class Solution
{
    public int[][] SpecialGrid(int n)
    {
        var grid = new int[1 << n][];
        for (var i = 0; i < grid.Length; i++)
            grid[i] = new int[1 << n];
        
        Fill(grid.Length, 0, 0, 0);
        return grid;

        void Fill(int side, int lo, int top, int left)
        {
            if (side == 1)
            {
                grid[top][left] = lo;
                return;
            }

            var half = side / 2;
            var range = half * half;

            Fill(half, lo + 0 * range, top,        left + half);
            Fill(half, lo + 1 * range, top + half, left + half);
            Fill(half, lo + 2 * range, top + half, left);
            Fill(half, lo + 3 * range, top,        left);
        }
    }
}