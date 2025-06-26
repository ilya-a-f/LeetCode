public class Solution
{
    public int LongestSubsequence(string s, int k)
    {
        var kbin = Convert.ToString(k, 2);

        if (s.Length < kbin.Length)
            return s.Length;

        var len = kbin.Length;
        var suf = s[^(len - 1)..];
        var cnt = s.AsSpan(..^len).Count('0');

        if (string.Compare(kbin[1..], suf) < 0 && s[^len] == '1')
            return cnt + len - 1;
        else
            return cnt + len;
    }
}