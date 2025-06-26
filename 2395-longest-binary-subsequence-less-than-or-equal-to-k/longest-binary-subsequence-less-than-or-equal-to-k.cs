public class Solution
{
    public int LongestSubsequence(string s, int k)
    {
        if (s.Length < Convert.ToString(k, 2).Length)
            return s.Length;

        var str = Convert.ToString(k, 2).Substring(1);
        var len = str.Length;
        var suf = s[^len..];
        var chr = s[^(len + 1)];
        var cnt = s.AsSpan()[..^(len + 1)].Count('0');

        if (string.Compare(str, suf) < 0 && chr == '1')
            return cnt + len;
        else
            return cnt + len + 1;
    }
}