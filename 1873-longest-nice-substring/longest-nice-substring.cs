public class Solution
{
    public string LongestNiceSubstring(string s)
    {
        var upper = 0;
        var lower = 0;
        var result = string.Empty;

        for (var i = 0; i < s.Length; i++, upper = 0, lower = 0)
        for (var j = i; j < s.Length; j++)
        {
            upper |= char.IsUpper(s[j]) ? 1 << s[j] : 0;
            lower |= char.IsLower(s[j]) ? 1 << s[j] : 0;

            if ((upper ^ lower) == 0 && j - i + 1 > result.Length)
                result = s.Substring(i, j - i + 1);
        }

        return result;
    }
}