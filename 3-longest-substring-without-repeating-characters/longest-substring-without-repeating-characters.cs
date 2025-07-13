public class Solution
{
    public int LengthOfLongestSubstring(string s)
    {
        var result = 0;
        var current = new HashSet<char>();

        for (int beg = 0, end = 0; end < s.Length; end++)
        {
            while (current.Contains(s[end]))
                current.Remove(s[beg++]);

            result = Math.Max(result, end - beg + 1);
            current.Add(s[end]);
        }

        return result;
    }
}