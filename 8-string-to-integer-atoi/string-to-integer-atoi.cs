public class Solution
{
    public int MyAtoi(string s)
    {
        var sign = 1;
        var index = 0;
        var result = 0;

        while (index < s.Length && char.IsWhiteSpace(s[index]))
            index++;
        
        if (index < s.Length && char.IsBetween(s[index], '+', '-'))
            sign = s[index++] == '-' ? -1 : +1;

        while (index < s.Length && char.IsDigit(s[index]))
        {
            try
            {
                var digit = s[index++] - '0';
                result = checked(result * 10 + digit);
            }
            catch (OverflowException)
            {
                return sign == 1 ? int.MaxValue : int.MinValue;
            }
        }

        return int.CopySign(result, sign);
    }
}