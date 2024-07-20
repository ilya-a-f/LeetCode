public class Solution
{
    public string GetSmallestString(string s)
    {
        for (var i = 1; i < s.Length; i++)
        {
            if (int.IsEvenInteger(s[i - 1] + s[i]) && s[i - 1] > s[i])
            {
                var buf = s.ToCharArray();
                (buf[i - 1], buf[i]) = (buf[i], buf[i - 1]);
                return new string(buf);
            }
        }

        return s;
    }
}