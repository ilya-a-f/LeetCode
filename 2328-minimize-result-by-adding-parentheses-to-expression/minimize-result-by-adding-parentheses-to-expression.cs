public class Solution
{
    public string MinimizeResult(string expression)
    {
        var result = string.Empty;
        var minValue = int.MaxValue;
        var plus = expression.IndexOf('+');
        var sL = expression[..plus];
        var sR = expression[++plus..];

        foreach (var (str1L, str1R) in SplitL(sL))
        foreach (var (str2L, str2R) in SplitR(sR))
        {
            var num1L = Parse(str1L);
            var num1R = Parse(str1R);
            var num2L = Parse(str2L);
            var num2R = Parse(str2R);

            var value = num1L * (num1R + num2L) * num2R;

            if (minValue > value)
            {
                minValue = value;
                result = $"{str1L}({str1R}+{str2L}){str2R}";
            }
        }

        return result;
        
        int Parse(string s) =>
            string.IsNullOrEmpty(s) ?
            1 : int.Parse(s);

        IEnumerable<(string, string)> SplitL(string s)
        {
            for (var i = 0; i < s.Length; i++)
                yield return (s[..i], s[i..]);
        }

        IEnumerable<(string, string)> SplitR(string s)
        {
            for (var i = 1; i <= s.Length; i++)
                yield return (s[..i], s[i..]);
        }
    }
}