public class Solution
{
    public bool HasSameDigits(string s)
    {
        var buff = new List<int>(s.Length);
        foreach (var c in s)
            buff.Add(c - '0');

        for (var len = buff.Count; len > 2; len--)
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