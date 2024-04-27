public class Solution
{
    public string MakeSmallestPalindrome(string s)
    {
        var buf = s.ToCharArray();

        for (int i = 0; i < buf.Length; i++)
        {
            var j = buf.Length - i - 1;
            buf[i] = buf[i] < buf[j] ? buf[i] : buf[j];
        }

        return new string(buf);
    }
}