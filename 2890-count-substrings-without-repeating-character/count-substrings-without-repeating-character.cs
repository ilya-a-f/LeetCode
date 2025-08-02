public class Solution
{
    public int NumberOfSpecialSubstrings(string s)
    {
        var result = 0;
        Span<int> chars = stackalloc int['z' + 1];

        for (int beg = 0, end = 0; end < s.Length; end++)
        {
            beg = Math.Max(beg, chars[s[end]]);
            chars[s[end]] = end + 1;
            result += end - beg + 1;
        }

        return result;
    }
}