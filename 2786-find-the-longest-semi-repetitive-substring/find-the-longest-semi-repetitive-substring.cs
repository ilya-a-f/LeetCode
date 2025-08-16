public class Solution
{
    public int LongestSemiRepetitiveSubstring(string s)
    {
        var result = 0;
        var adjacent = 0;

        for (int beg = 0, end = 0; end < s.Length; end++)
        {
            if (end > 0 && s[end - 1] == s[end])
                adjacent += 1;

            while (adjacent > 1)
            {
                if (s[beg] == s[beg + 1])
                    adjacent -= 1;

                beg += 1;
            }

            result = Math.Max(result, end - beg + 1);
        }

        return result;
    }
}