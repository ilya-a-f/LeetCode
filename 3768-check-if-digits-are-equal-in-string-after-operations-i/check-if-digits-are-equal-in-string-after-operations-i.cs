public class Solution
{
    public bool HasSameDigits(string s)
    {
        var buff = s.Select(c => c - '0').ToArray();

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