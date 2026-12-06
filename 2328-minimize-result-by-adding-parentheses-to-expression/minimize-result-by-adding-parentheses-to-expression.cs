public class Solution
{
    public string MinimizeResult(string expression)
    {
        var resultI = 0;
        var resultJ = 0;
        var minValue = int.MaxValue;
        var span = expression.AsSpan();
        var plus = expression.IndexOf('+');

        for (var i = 0; i <  plus; i++)
        for (var j = plus + 2; j <= expression.Length; j++)
        {
            var a = Parse(span[..i]);
            var b = Parse(span[i..plus]);
            var c = Parse(span[(plus + 1)..j]);
            var d = Parse(span[j..]);

            var value = a * (b + c) * d;

            if (minValue > value)
            {
                minValue = value;
                resultI = i;
                resultJ = j;
            }
        }

        var result = new StringBuilder(span.Length + 2);
        result.Append(span[..resultI]);
        result.Append("(");
        result.Append(span[resultI..plus]);
        result.Append("+");
        result.Append(span[(plus + 1)..resultJ]);
        result.Append(")");
        result.Append(span[resultJ..]);
        return result.ToString();

        static int Parse(ReadOnlySpan<char> s) =>
            s.IsEmpty ? 1 : int.Parse(s);
    }
}