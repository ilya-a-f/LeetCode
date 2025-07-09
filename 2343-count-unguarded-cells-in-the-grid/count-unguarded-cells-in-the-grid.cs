public class Solution
{
    public int CountUnguarded(int m, int n, int[][] guards, int[][] walls)
    {
        var guarded = new char[m, n];
        var guardedFromLeft = false;
        var guardedFromRight = false;
        var guardedFromTop = false;
        var guardedFromBottom = false;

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

        for (var i = 0; i < m; i++, guardedFromLeft = false, guardedFromRight = false)
        for (var j = 0; j < n; j++)
        {
            switch (guarded[i, j])
            {
                case 'G':
                    guardedFromLeft = true;
                    break;
                
                case 'W':
                    guardedFromLeft = false;
                    break;

                case var _ when guardedFromLeft:
                    guarded[i, j] = '+';
                    break;
            }

            var k = n - j - 1;
            switch (guarded[i, k])
            {
                case 'G':
                    guardedFromRight = true;
                    break;
                
                case 'W':
                    guardedFromRight = false;
                    break;
                
                case var _ when guardedFromRight:
                    guarded[i, k] |= '+';
                    break;
            }
        }

        for (var j = 0; j < n; j++, guardedFromTop = false, guardedFromBottom = false)
        for (var i = 0; i < m; i++)
        {
            switch (guarded[i, j])
            {
                case 'G':
                    guardedFromTop = true;
                    break;
                
                case 'W':
                    guardedFromTop = false;
                    break;

                case var _ when guardedFromTop:
                    guarded[i, j] = '+';
                    break;
            }

            var k = m - i - 1;
            switch (guarded[k, j])
            {
                case 'G':
                    guardedFromBottom = true;
                    break;
                
                case 'W':
                    guardedFromBottom = false;
                    break;
                
                case var _ when guardedFromBottom:
                    guarded[k, j] |= '+';
                    break;
            }
        }

        var result = 0;
        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
            result += guarded[i, j] == '\0' ? 1 : 0;

        return result;
    }
}