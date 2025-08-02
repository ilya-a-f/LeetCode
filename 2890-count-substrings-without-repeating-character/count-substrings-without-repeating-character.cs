public class Solution
{
    public int NumberOfSpecialSubstrings(string s)
    {
        var result = 0;
        var chars = new HashSet<char>();

        for (int beg = 0, end = 0; end < s.Length; end++)
        {
            while (!chars.Add(s[end]))
                chars.Remove(s[beg++]);

            result += end - beg + 1;
        }

        return result;
    }
}