public class Solution
{
    public int[][] SpecialGrid(int n)
    {
        var grid = new int[1 << n][];
        var value = 0;

        for (var i = 0; i < grid.Length; i++)
            grid[i] = new int[1 << n];

        Fill(n, top: 0, left: 0);
        return grid;

        void Fill(int level, int top, int left)
        {
            if (level == 0)
            {
                grid[top][left] = value++;
                return;
            }

            var next = 1 << level - 1;

            Fill(level - 1, top,        left + next);
            Fill(level - 1, top + next, left + next);
            Fill(level - 1, top + next, left);
            Fill(level - 1, top,        left);
        }
    }
}