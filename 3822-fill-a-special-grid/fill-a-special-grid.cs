public class Solution
{
    public int[][] SpecialGrid(int n)
    {
        var grid = new int[1 << n][];
        var value = 0;

        for (var i = 0; i < grid.Length; i++)
            grid[i] = new int[1 << n];

        Fill(grid.Length, top: 0, left: 0);
        return grid;

        void Fill(int side, int top, int left)
        {
            if (side == 1)
            {
                grid[top][left] = value++;
                return;
            }

            var half = side / 2;

            Fill(half, top,        left + half);
            Fill(half, top + half, left + half);
            Fill(half, top + half, left);
            Fill(half, top,        left);
        }
    }
}