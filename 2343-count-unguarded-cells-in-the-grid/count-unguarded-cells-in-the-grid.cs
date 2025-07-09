public class Solution
{
    public int CountUnguarded(int m, int n, int[][] guards, int[][] walls)
    {
        var result = 0;
        var guarded = Init();

        for (var i = 0; i < m; i++)
        {
            var visibleFromLeft = false;
            var visibleFromRight = false;

            for (var j = 0; j < n; j++)
            {
                var k = n - j - 1;
                MarkVisible(i, j, ref visibleFromLeft);
                MarkVisible(i, k, ref visibleFromRight);
            }
        }

        for (var j = 0; j < n; j++)
        {
            var visibleFromTop = false;
            var visibleFromBottom = false;

            for (var i = 0; i < m; i++)
            {
                var k = m - i - 1;
                MarkVisible(i, j, ref visibleFromTop);
                MarkVisible(k, j, ref visibleFromBottom);
            }
        }

        return m * n - guards.Length - walls.Length - result;

        void MarkVisible(int row, int col, ref bool visible)
        {
            if (guarded[row, col] == 'G')
                visible = true;
            else if (guarded[row, col] == 'W')
                visible = false;
            else if (visible && guarded[row, col] != '+')
            {
                guarded[row, col] = '+';
                result += 1;
            }
        }

        char[,] Init()
        {
            var guarded = new char[m, n];

            foreach (var guard in guards)
            {
                var row = guard[0];
                var col = guard[1];
                guarded[row, col] = 'G';
            }

            foreach (var wall in walls)
            {
                var row = wall[0];
                var col = wall[1];
                guarded[row, col] = 'W';
            }

            return guarded;
        }
    }
}