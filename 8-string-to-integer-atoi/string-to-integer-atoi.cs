public class Solution
{
    public int MyAtoi(string s)
    {
        var sign = 1;
        var index = 0;
        var result = 0L;

        while (index < s.Length && char.IsWhiteSpace(s[index]))
            index++;
        
        if (index < s.Length && (s[index] == '-' || s[index] == '+'))
            sign = (s[index++] == '-') ? -1 : +1;

        while (index < s.Length && char.IsDigit(s[index]))
        {
            result = result * 10 + s[index++] - '0';

            var rounded = (int)long.Clamp(result * sign, int.MinValue, int.MaxValue);
            if (result * sign != rounded)
                return rounded;
        }

        return (int)result * sign;
    }
}