public class Solution
{
    enum Cell { Unguarded = 0, Guarded, Guard, Wall }

    public int CountUnguarded(int m, int n, int[][] guards, int[][] walls)
    {
        var guarded = 0;
        var grid = new Cell[m, n];
        Array.ForEach(walls,  w => grid[w[0], w[1]] = Cell.Wall);
        Array.ForEach(guards, g => grid[g[0], g[1]] = Cell.Guard);

        for (var i = 0; i < m; i++)
        {
            var visibleFromLeft = false;
            var visibleFromRight = false;

            for (var j = 0; j < n; j++)
            {
                var k = n - j - 1;
                guarded += MarkGuarded(i, j, ref visibleFromLeft);
                guarded += MarkGuarded(i, k, ref visibleFromRight);
            }
        }

        for (var j = 0; j < n; j++)
        {
            var visibleFromTop = false;
            var visibleFromBottom = false;

            for (var i = 0; i < m; i++)
            {
                var k = m - i - 1;
                guarded += MarkGuarded(i, j, ref visibleFromTop);
                guarded += MarkGuarded(k, j, ref visibleFromBottom);
            }
        }

        return m * n - guards.Length - walls.Length - guarded;

        int MarkGuarded(int row, int col, ref bool visible)
        {
            if (grid[row, col] == Cell.Unguarded && visible)
            {
                grid[row, col] = Cell.Guarded;
                return 1;
            }

            if (grid[row, col] == Cell.Guard)
                visible = true;

            if (grid[row, col] == Cell.Wall)
                visible = false;

            return 0;
        }
    }
}