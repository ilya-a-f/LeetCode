public class Solution
{
    public string MakeSmallestPalindrome(string s)
    {
        var buf = s.ToCharArray();

        for (var i = 0; i < buf.Length; i++)
        {
            buf[i] = (char)Math.Min(buf[i], buf[^(i+1)]);
        }

        return new string(buf);
    }
}