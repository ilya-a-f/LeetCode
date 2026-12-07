public class Solution
{
    public string MinimizeResult(string expression)
    {
        var n = expression.Length;
        var result = (L: -1, R: -1);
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

        var length = expression.Length + 2;
        return string.Create(length, result, BuildString);

        void BuildString(Span<char> buffer, (int, int) result)
        {
            var (l, r) = result;

            expression.AsSpan(0..l).CopyTo(buffer);
            buffer = buffer[l..];

            buffer[0] = '(';
            buffer = buffer[1..];

            expression.AsSpan(l..p).CopyTo(buffer);
            buffer = buffer[(p - l)..];

            buffer[0] = '+';
            buffer = buffer[1..];

            expression.AsSpan((p + 1)..r).CopyTo(buffer);
            buffer = buffer[(r - p - 1)..];

            buffer[0] = ')';
            buffer = buffer[1..];

            expression.AsSpan(r..n).CopyTo(buffer);
            buffer = buffer[(n - r)..];
        }

        int Parse(int from, int to) => from == to ? 1 :
            int.Parse(expression.AsSpan(from..to));
    }
}