public class Solution
{
    public int FindLonelyPixel(char[][] picture)
    {
        var result = 0;
        var m = picture.Length;
        var n = picture[0].Length;
        var v = new int[m];
        var h = new int[n];

        for (var r = 0; r < m; r++)
        for (var c = 0; c < n; c++)
        {
            v[r] += picture[r][c] == 'B' ? 1 : 0;
            h[c] += picture[r][c] == 'B' ? 1 : 0;
        }

        for (var r = 0; r < m; r++)
        for (var c = 0; c < n; c++)
        {
            if (picture[r][c] == 'B' &&
                h[c] == 1 && v[r] == 1)
                result += 1;
        }

        return result;
    }
}