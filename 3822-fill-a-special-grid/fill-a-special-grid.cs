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

            side /= 2;

            Fill(side, lo + 0 * side * side, top, left + side);
            Fill(side, lo + 1 * side * side, top + side, left + side);
            Fill(side, lo + 2 * side * side, top + side, left);
            Fill(side, lo + 3 * side * side, top, left);
        }
    }
}