public class Solution
{
    public int FindLonelyPixel(char[][] picture)
    {
        var result = 0;
        var m = picture.Length;
        var n = picture[0].Length;
        Span<int> v = stackalloc int[m];
        Span<int> h = stackalloc int[n];

        for (var r = 0; r < m; r++)
        for (var c = 0; c < n; c++)
        {
            v[r] += picture[r][c] == 'B' ? 1 : 0;
            h[c] += picture[r][c] == 'B' ? 1 : 0;
        }

        for (var r = 0; r < m; r++)
        for (var c = 0; c < n; c++)
        {
            result += h[c] == 1 && v[r] == 1 &&
                picture[r][c] == 'B' ? 1 : 0;
        }

        return result;
    }
}