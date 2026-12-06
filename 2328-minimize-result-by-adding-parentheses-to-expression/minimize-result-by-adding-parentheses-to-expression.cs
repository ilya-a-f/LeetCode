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
            var a = Parse(expression[..i]);
            var b = Parse(expression[i..plus]);
            var c = Parse(expression[(plus + 1)..j]);
            var d = Parse(expression[j..]);

            var value = a * (b + c) * d;

            if (minValue > value)
            {
                minValue = value;
                resultI = i;
                resultJ = j;
            }
        }

        var result = "";
        result += $"{expression[..resultI]}";
        result += "(";
        result += $"{expression[resultI..plus]}";
        result += "+";
        result += $"{expression[(plus + 1)..resultJ]}";
        result += ")";
        result += $"{expression[resultJ..]}";
        return result;

        static int Parse(ReadOnlySpan<char> s) =>
            s.IsEmpty ? 1 : int.Parse(s);
    }
}