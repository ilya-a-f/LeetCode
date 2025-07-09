public class Solution
{
    public int CountUnguarded(int m, int n, int[][] guards, int[][] walls)
    {
        var guarded = 0;
        var grid = new char[m, n];
        Array.ForEach(walls,  w => grid[w[0], w[1]] = 'W');
        Array.ForEach(guards, g => grid[g[0], g[1]] = 'G');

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
            switch (grid[row, col])
            {
                case 'G':
                    visible = true;
                    return 0;

                case 'W':
                    visible = false;
                    return 0;

                case '\0' when visible:
                    grid[row, col] = '+';
                    return 1;

                default:
                    return 0;
            }
        }
    }
}