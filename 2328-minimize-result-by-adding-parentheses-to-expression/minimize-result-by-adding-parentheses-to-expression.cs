public class Solution
{
    public string MinimizeResult(string expression)
    {
        var result = (-1, -1);
        var n = expression.Length;
        var minValue = int.MaxValue;
        var p = expression.IndexOf('+');

        for (var i = 0; i < p; i++)
        for (var j = p + 2; j <= n; j++)
        {
            var a = Parse(0, i);
            var b = Parse(i, p);
            var c = Parse(p + 1, j);
            var d = Parse(j, n);

            var value = a * (b + c) * d;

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