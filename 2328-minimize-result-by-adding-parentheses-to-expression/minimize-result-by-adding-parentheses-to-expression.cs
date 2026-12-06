public class Solution
{
    public string MinimizeResult(string expression)
    {
        var result = (-1, -1);
        var n = expression.Length;
        var minValue = int.MaxValue;
        var plus = expression.IndexOf('+');

        for (var i = 0; i < plus; i++)
        for (var j = plus + 2; j <= n; j++)
        {
            var a = Parse(0..i);
            var b = Parse(i..plus);
            var c = Parse((plus + 1)..j);
            var d = Parse(j..n);

            var value = a * (b + c) * d;

            if (minValue > value)
            {
                minValue = value;
                result = (i, j);
            }
        }

        return BuildResult(result);

        int Parse(Range r) =>
            r.Start.Value != r.End.Value ?
            int.Parse(expression.AsSpan(r)) : 1;

        string BuildResult((int, int) result)
        {
            var (i, j) = result;
            var span = expression.AsSpan();
            var length = expression.Length + 2;
            var buffer = new StringBuilder(length);

            buffer.Append(span[..i]);
            buffer.Append('(');
            buffer.Append(span[i..plus]);
            buffer.Append('+');
            buffer.Append(span[(plus + 1)..j]);
            buffer.Append(')');
            buffer.Append(span[j..]);

            return buffer.ToString();
        }
    }
}