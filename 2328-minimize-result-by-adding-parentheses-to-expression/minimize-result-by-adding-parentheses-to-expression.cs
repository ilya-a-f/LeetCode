public class Solution
{
    public string MinimizeResult(string expression)
    {
        var result = string.Empty;
        var minValue = int.MaxValue;
        var plus = expression.IndexOf('+');
        var sL = expression[..plus];
        var sR = expression[++plus..];

        for (var i = 0; i <  sL.Length; i++)
        for (var j = 1; j <= sR.Length; j++)
        {
            var a = Parse(sL.AsSpan(..i));
            var b = Parse(sL.AsSpan(i..));
            var c = Parse(sR.AsSpan(..j));
            var d = Parse(sR.AsSpan(j..));

            var value = a * (b + c) * d;

            if (minValue > value)
            {
                minValue = value;
                result  = $"{sL.AsSpan(..i)}";
                result += "(";
                result += $"{sL.AsSpan(i..)}";
                result += "+";
                result += $"{sR.AsSpan(..j)}";
                result += ")";
                result += $"{sR.AsSpan(j..)}";
            }
        }

        return result;
        
        int Parse(ReadOnlySpan<char> s) =>
            s.IsEmpty ? 1 : int.Parse(s);
    }
}