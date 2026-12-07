public class Solution
{
    [System.Runtime.CompilerServices.SkipLocalsInit]
    public string MinimizeResult(string expression)
    {
        var result = (-1, -1);
        var n = expression.Length;
        var minValue = int.MaxValue;
        var p = expression.IndexOf('+');
        var (minL, maxL) = (0, p - 1);
        var (minR, maxR) = (p + 2, n);

        Span<int> a = stackalloc int[n + 1];
        Span<int> b = stackalloc int[n + 1];
        Span<int> c = stackalloc int[n + 1];
        Span<int> d = stackalloc int[n + 1];

        for (var l = minL; l <= maxL; l++)
        {
            a[l] = Parse(0, l);
            b[l] = Parse(l, p);
        }

        for (var r = minR; r <= maxR; r++)
        {
            c[r] = Parse(p + 1, r);
            d[r] = Parse(r, n);
        }

        for (var l = minL; l <= maxL; l++)
        for (var r = minR; r <= maxR; r++)
        {
            var value = a[l] * (b[l] + c[r]) * d[r];

            if (minValue > value)
            {
                minValue = value;
                result = (l, r);
            }
        }

        return BuildResult(result.Item1, result.Item2);

        int Parse(int from, int to) => from == to ? 1 :
            int.Parse(expression.AsSpan(from..to));

        string BuildResult(int l, int r)
        {
            var length = expression.Length + 2;
            var buffer = new StringBuilder(length);

            buffer.Append(expression.AsSpan(0..l));
            buffer.Append('(');
            buffer.Append(expression.AsSpan(l..p));
            buffer.Append('+');
            buffer.Append(expression.AsSpan((p + 1)..r));
            buffer.Append(')');
            buffer.Append(expression.AsSpan(r..n));

            return buffer.ToString();
        }
    }
}