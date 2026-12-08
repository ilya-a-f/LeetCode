public class Solution
{
    public string MinimizeResult(string expression)
    {
        var result = (L: 0, R: 0);
        var n = expression.Length;
        var minValue = int.MaxValue;
        var p = expression.IndexOf('+');
        var (minL, maxL) = (0, p - 1);
        var (minR, maxR) = (p + 2, n);

        for (var l = minL; l <= maxL; l++)
        for (var r = minR; r <= maxR; r++)
        {
            var a = Parse(0, l);
            var b = Parse(l, p);
            var c = Parse(p + 1, r);
            var d = Parse(r, n);

            var value = a * (b + c) * d;

            if (minValue > value)
            {
                minValue = value;
                result = (l, r);
            }
        }

        return BuildResult(result.L, result.R);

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

        int Parse(int from, int to) => from == to ? 1 :
            int.Parse(expression.AsSpan(from..to));
    }
}