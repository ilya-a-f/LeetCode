public class Solution
{
    public bool HasSameDigits(string s)
    {
        var buff = new StringBuilder(s);

        while (buff.Length > 2)
        {
            for (var i = 0; i < buff.Length - 1; i++)
                buff[i] = (char)((buff[i] + buff[i + 1]) % 10);

            buff.Length -= 1;
        }

        return buff[0] == buff[1];
    }
}