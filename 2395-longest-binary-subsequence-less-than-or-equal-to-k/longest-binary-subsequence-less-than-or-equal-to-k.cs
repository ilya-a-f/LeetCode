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

        switch (string.Compare(str, suf))
        {
            case > 0 when chr == '0':
                return cnt + 1 + len;

            case > 0 when chr == '1':
                return cnt + 1 + len;
            
            case < 0 when chr == '0':
                return cnt + 1 + len;

            case < 0 when chr == '1':
                return cnt + len;
            
            case 0 when chr == '0':
                return cnt + 1 + len;
            
            case 0 when chr == '1':
                return cnt + 1 + len;
        }

        return 0;        
    }
}