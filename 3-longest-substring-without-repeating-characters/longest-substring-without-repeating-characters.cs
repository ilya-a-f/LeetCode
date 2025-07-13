public class Solution
{
    public int LengthOfLongestSubstring(string s)
    {
        var result = 0;
        var chars = new HashSet<char>();

        for (int beg = 0, end = 0; end < s.Length; end++)
        {
            while (!chars.Add(s[end]))
                chars.Remove(s[beg++]);

            result = Math.Max(result, end - beg + 1);
        }

        return result;
    }
}