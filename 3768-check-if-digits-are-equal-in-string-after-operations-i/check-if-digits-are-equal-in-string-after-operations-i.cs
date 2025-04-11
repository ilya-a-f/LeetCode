public class Solution
{
    public bool HasSameDigits(string s)
    {
        var buff = new int[s.Length];

        for (var i = 0; i < s.Length; i++)
        {
            buff[i] = s[i] - '0';
        }

        for (var len = buff.Length; len > 2; len--)
        {
            for (var i = 0; i + 1 < len; i++)
            {
                buff[i] += buff[i + 1];
                buff[i] %= 10;
            }
        }

        return buff[0] == buff[1];
    }
}