public class Solution
{
    public int MyAtoi(string s)
    {
        int sign = 0, index = 0, result = 0;

        try
        {
            Parse();
        }
        catch (OverflowException)
        {
            return sign == -1 ? int.MinValue : int.MaxValue;
        }

        return int.CopySign(result, sign);

        void Parse()
        {
            // Ignore any leading whitespace
            while (index < s.Length && char.IsWhiteSpace(s[index]))
                index++;

            // Determine the sign
            if (index < s.Length && char.IsBetween(s[index], '+', '-'))
                sign = s[index++] == '-' ? -1 : 1;

            // Read the integer
            while (index < s.Length && char.IsDigit(s[index]))
                result = checked(result * 10 - '0' + s[index++]);
        }
    }
}