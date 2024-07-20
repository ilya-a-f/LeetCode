public class Solution
{
    public string GetSmallestString(string s)
    {
        var buf = s.ToCharArray();

        for (var i = 1; i < s.Length; i++)
        {
            if (int.IsEvenInteger(s[i] + s[i - 1]) && s[i] < s[i - 1])
            {
                var tmp = buf[i - 1];
                buf[i - 1] = buf[i];
                buf[i] = tmp;
                break;
            }
        }

        return new string(buf);
    }
}