public class Solution
{
    public int CountUnguarded(int m, int n, int[][] guards, int[][] walls)
    {
        var guarded = 0;
        var grid = InitGrid();

        for (var i = 0; i < m; i++)
        {
            var visibleFromLeft = false;
            var visibleFromRight = false;

            for (var j = 0; j < n; j++)
            {
                var k = n - j - 1;
                guarded += CheckGuarded(i, j, ref visibleFromLeft);
                guarded += CheckGuarded(i, k, ref visibleFromRight);
            }
        }

        for (var j = 0; j < n; j++)
        {
            var visibleFromTop = false;
            var visibleFromBottom = false;

            for (var i = 0; i < m; i++)
            {
                var k = m - i - 1;
                guarded += CheckGuarded(i, j, ref visibleFromTop);
                guarded += CheckGuarded(k, j, ref visibleFromBottom);
            }
        }

        return m * n - guards.Length - walls.Length - guarded;

        int CheckGuarded(int row, int col, ref bool visible)
        {
            if (grid[row, col] == 'G')
                visible = true;
            else if (grid[row, col] == 'W')
                visible = false;
            else if (visible && grid[row, col] != '+')
            {
                grid[row, col] = '+';
                return 1;
            }

            return 0;
        }

        char[,] InitGrid()
        {
            var grid = new char[m, n];

            foreach (var guard in guards)
            {
                var row = guard[0];
                var col = guard[1];
                grid[row, col] = 'G';
            }

            foreach (var wall in walls)
            {
                var row = wall[0];
                var col = wall[1];
                grid[row, col] = 'W';
            }

            return grid;
        }
    }
}