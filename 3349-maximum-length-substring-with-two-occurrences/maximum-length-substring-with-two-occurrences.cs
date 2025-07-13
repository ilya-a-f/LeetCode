public class Solution
{
    public int MaximumLengthSubstring(string s)
    {
        var result = 0;
        var chars = new int['z' + 1];

        for (int beg = 0, end = 0; end < s.Length; end++)
        {
            chars[s[end]] += 1;

            while (chars[s[end]] > 2)
                chars[s[beg++]] -= 1;

            result = Math.Max(result, end - beg + 1);
        }

        return result;
    }
}