public class Solution
{
    public string MinimizeResult(string expression)
    {
        var resultI = 0;
        var resultJ = 0;
        var minValue = int.MaxValue;
        var span = expression.AsSpan();
        var plus = expression.IndexOf('+');
        var sL = expression.AsSpan(..plus);
        var sR = expression.AsSpan((plus + 1)..);

        for (var i = 0; i <  plus; i++)
        for (var j = 1; j <= sR.Length; j++)
        {
            var a = Parse(expression[..i]);
            var b = Parse(expression[i..plus]);
            var c = Parse(sR[..j]);
            var d = Parse(sR[j..]);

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
        result += $"{sR[..resultJ]}";
        result += ")";
        result += $"{sR[resultJ..]}";
        return result;

        static int Parse(ReadOnlySpan<char> s) =>
            s.IsEmpty ? 1 : int.Parse(s);
    }
}