public class Solution
{
    public bool HasSameDigits(string s)
    {
        var buff = s.Select(c => c - '0').ToList();

        for (var len = buff.Count; len > 2; len--)
        {
            for (var i = 1; i < len; i++)
            {
                buff[i - 1] += buff[i];
                buff[i - 1] %= 10;
            }
        }

        return buff[0] == buff[1];
    }
}