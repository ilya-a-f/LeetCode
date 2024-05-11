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
            var ch = s[j];
            var len = j - i + 1;

            upper |= char.IsUpper(ch) ? 1 << ch : 0;
            lower |= char.IsLower(ch) ? 1 << ch : 0;

            if ((upper ^ lower) == 0 && len > result.Length)
                result = s.Substring(i, len);
        }

        return result;
    }
}