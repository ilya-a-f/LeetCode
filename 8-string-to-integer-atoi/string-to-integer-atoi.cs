public class Solution
{
    public int MyAtoi(string s)
    {
        int sign = 0, index = 0, result = 0;

        try
        {
            // Whitespace
            while (index < s.Length && char.IsWhiteSpace(s[index]))
                index++;

            // Signedness
            if (index < s.Length && char.IsBetween(s[index], '+', '-'))
                sign = s[index++] == '-' ? -1 : 1;

            // Conversion
            while (index < s.Length && char.IsDigit(s[index]))
                result = checked(s[index++] - '0' + result * 10);
        }
        catch (OverflowException)
        {
            // Rounding
            return sign == -1 ? int.MinValue : int.MaxValue;
        }

        return int.CopySign(result, sign);
    }
}