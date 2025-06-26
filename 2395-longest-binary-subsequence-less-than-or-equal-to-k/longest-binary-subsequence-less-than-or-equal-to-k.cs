public class Solution
{
    public int LongestSubsequence(string s, int k)
    {
        var kbin = Convert.ToString(k, 2);

        if (s.Length < kbin.Length)
            return s.Length;

        var str = kbin;
        var len = str.Length - 1;
        var suf = s[^len..];
        var chr = s[^(len + 1)];
        var cnt = s.AsSpan()[..^(len + 1)].Count('0');

        if (string.Compare(str[1..], suf) < 0 && chr == '1')
            return cnt + len;
        else
            return cnt + len + 1;
    }
}