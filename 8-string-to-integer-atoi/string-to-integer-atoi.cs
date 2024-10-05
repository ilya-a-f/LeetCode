public class Solution
{
    public int MyAtoi(string s)
    {
        var sign = 0;
        var index = 0;
        var result = 0;

        // Ignore any leading whitespace
        while (index < s.Length && char.IsWhiteSpace(s[index]))
            index++;

        // Determine the sign
        if (index < s.Length && char.IsBetween(s[index], '+', '-'))
            sign = s[index++] == '-' ? -1 : 1;

        // Read the integer
        while (index < s.Length && char.IsDigit(s[index]))
        {
            try
            {
                var digit = s[index++] - '0';
                result = checked(result * 10 + digit);
            }
            catch (OverflowException) // Rounding
            {
                return sign == -1 ? int.MinValue : int.MaxValue;
            }
        }

        return int.CopySign(result, sign);
    }
}