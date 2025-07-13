public class Solution
{
    public int LengthOfLongestSubstringTwoDistinct(string s)
    {
        var result = 0;
        var current = new Dictionary<char, int>();

        for (int beg = 0, end = 0; end < s.Length; end++)
        {
            current.TryAdd(s[end], 0);
            current[s[end]] += 1;

            for (; current.Count > 2; beg++)
            {
                if (--current[s[beg]] == 0)
                    current.Remove(s[beg]);
            }

            result = Math.Max(result, end - beg + 1);
        }

        return result;
    }
}