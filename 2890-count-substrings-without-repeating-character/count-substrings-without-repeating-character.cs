public class Solution
{
    public int NumberOfSpecialSubstrings(string s)
    {
        var result = 0;
        var chars = new Dictionary<char, int>();

        for (int beg = 0, end = 0; end < s.Length; end++)
        {
            if (chars.TryGetValue(s[end], out var pre) && pre > beg)
                beg = pre;

            result += end - beg + 1;
            chars[s[end]] = end + 1;
        }

        return result;
    }
}