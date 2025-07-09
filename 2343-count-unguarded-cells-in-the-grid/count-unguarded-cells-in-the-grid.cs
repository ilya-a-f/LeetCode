public class Solution
{
    public int CountUnguarded(int m, int n, int[][] guards, int[][] walls)
    {
        var guarded = new bool[m, n];
        var guardedFromLeft = false;
        var guardedFromRight = false;
        var guardedFromTop = false;
        var guardedFromBottom = false;
        var dict = new Dictionary<(int, int), char>();

        foreach (var guard in guards)
        {
            var row = guard[0];
            var col = guard[1];
            dict[(row, col)] = 'G';
        }

        foreach (var wall in walls)
        {
            var row = wall[0];
            var col = wall[1];
            dict[(row, col)] = 'W';
        }

        for (var i = 0; i < m; i++, guardedFromLeft = false, guardedFromRight = false)
        for (var j = 0; j < n; j++)
        {
            switch (dict.GetValueOrDefault((i, j)))
            {
                case 'G':
                    guardedFromLeft = true;
                    guarded[i, j] = true;
                    break;
                
                case 'W':
                    guardedFromLeft = false;
                    guarded[i, j] = true;
                    break;

                default:
                    guarded[i, j] |= guardedFromLeft;
                    break;
            }

            var k = n - j - 1;
            switch (dict.GetValueOrDefault((i, k)))
            {
                case 'G':
                    guardedFromRight = true;
                    guarded[i, k] = true;
                    break;
                
                case 'W':
                    guardedFromRight = false;
                    guarded[i, k] = true;
                    break;
                
                default:
                    guarded[i, k] |= guardedFromRight;
                    break;
            }
        }

        for (var j = 0; j < n; j++, guardedFromTop = false, guardedFromBottom = false)
        for (var i = 0; i < m; i++)
        {
            switch (dict.GetValueOrDefault((i, j)))
            {
                case 'G':
                    guardedFromTop = true;
                    guarded[i, j] = true;
                    break;
                
                case 'W':
                    guardedFromTop = false;
                    guarded[i, j] = true;
                    break;

                default:
                    guarded[i, j] |= guardedFromTop;
                    break;
            }

            var k = m - i - 1;
            switch (dict.GetValueOrDefault((k, j)))
            {
                case 'G':
                    guardedFromBottom = true;
                    guarded[k, j] = true;
                    break;
                
                case 'W':
                    guardedFromBottom = false;
                    guarded[k, j] = true;
                    break;
                
                default:
                    guarded[k, j] |= guardedFromBottom;
                    break;
            }
        }

        var result = 0;
        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
            result += guarded[i, j] == false ? 1 : 0;

        return result;
    }
}