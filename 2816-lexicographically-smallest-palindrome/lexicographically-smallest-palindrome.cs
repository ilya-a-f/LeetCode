public class Solution
{
    public string MakeSmallestPalindrome(string s)
    {
        var buf = s.ToCharArray();

        for (int i = 0, j = buf.Length - 1; i < buf.Length; i++, j--)
        {
            buf[i] = (char)Math.Min(buf[i], buf[j]);
        }

        return new string(buf);
    }
}