public class Solution
{
    public int CountUnguarded(int m, int n, int[][] guards, int[][] walls)
    {
        var result = m * n;
        var guarded = new char[m, n];
        var visibleFromLeft   = false;
        var visibleFromRight  = false;
        var visibleFromTop    = false;
        var visibleFromBottom = false;

        foreach (var guard in guards)
        {
            result -= 1;
            var row = guard[0];
            var col = guard[1];
            guarded[row, col] = 'G';
        }

        foreach (var wall in walls)
        {
            result -= 1;
            var row = wall[0];
            var col = wall[1];
            guarded[row, col] = 'W';
        }

        for (var i = 0; i < m; i++, visibleFromLeft = false, visibleFromRight = false)
        for (var j = 0; j < n; j++)
        {
            MarkVisible(i,         j, ref visibleFromLeft);
            MarkVisible(i, n - j - 1, ref visibleFromRight);
        }

        for (var j = 0; j < n; j++, visibleFromTop = false, visibleFromBottom = false)
        for (var i = 0; i < m; i++)
        {
            MarkVisible(i,         j, ref visibleFromTop);
            MarkVisible(m - i - 1, j, ref visibleFromBottom);
        }

        return result;

        void MarkVisible(int row, int col, ref bool visible)
        {
            if (guarded[row, col] == 'G')
                visible = true;
            else if (guarded[row, col] == 'W')
                visible = false;
            else if (visible && guarded[row, col] != '+')
            {
                guarded[row, col] = '+';
                result -= 1;
            }
        }
    }
}