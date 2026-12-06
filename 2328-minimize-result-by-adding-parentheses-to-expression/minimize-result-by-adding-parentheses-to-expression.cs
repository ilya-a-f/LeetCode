public class Solution
{
    public string MinimizeResult(string expression)
    {
        var result = (-1, -1);
        var n = expression.Length;
        var minValue = int.MaxValue;
        var p = expression.IndexOf('+');

        var a = new int[p];
        var b = new int[p];

        for (var i = 0; i < p; i++)
        {
            a[i] = Parse(0, i);
            b[i] = Parse(i, p);
        }

        var c = new int[n + 1];
        var d = new int[n + 1];

        for (var j = p + 2; j <= n; j++)
        {
            c[j] = Parse(p + 1, j);
            d[j] = Parse(j, n);
        }

        for (var i = 0; i < p; i++)
        for (var j = p + 2; j <= n; j++)
        {
            var value = a[i] * (b[i] + c[j]) * d[j];

            if (minValue > value)
            {
                minValue = value;
                result = (i, j);
            }
        }

        return BuildResult(result.Item1, result.Item2);

        int Parse(int from, int to) => from == to ? 1 :
            int.Parse(expression.AsSpan(from..to));

        string BuildResult(int i, int j)
        {
            var length = expression.Length + 2;
            var buffer = new StringBuilder(length);

            buffer.Append(expression.AsSpan(0..i));
            buffer.Append('(');
            buffer.Append(expression.AsSpan(i..p));
            buffer.Append('+');
            buffer.Append(expression.AsSpan((p + 1)..j));
            buffer.Append(')');
            buffer.Append(expression.AsSpan(j..n));

            return buffer.ToString();
        }
    }
}