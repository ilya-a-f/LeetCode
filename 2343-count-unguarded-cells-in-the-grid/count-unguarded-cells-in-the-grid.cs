public class Solution
{
    public int CountUnguarded(int m, int n, int[][] guards, int[][] walls)
    {
        var result = m * n;
        var guarded = new char[m, n];
        var guardedFromLeft   = false;
        var guardedFromRight  = false;
        var guardedFromTop    = false;
        var guardedFromBottom = false;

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

        for (var i = 0; i < m; i++, guardedFromLeft = false, guardedFromRight = false)
        for (var j = 0; j < n; j++)
        {
            MarkVisible(i,         j, ref guardedFromLeft);
            MarkVisible(i, n - j - 1, ref guardedFromRight);
        }

        for (var j = 0; j < n; j++, guardedFromTop = false, guardedFromBottom = false)
        for (var i = 0; i < m; i++)
        {
            MarkVisible(i,         j, ref guardedFromTop);
            MarkVisible(m - i - 1, j, ref guardedFromBottom);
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