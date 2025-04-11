public class Solution
{
    public bool HasSameDigits(string s)
    {
        var buff = new int[s.Length];
        var index = 0;
        foreach (var c in s)
            buff[index++] = c - '0';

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