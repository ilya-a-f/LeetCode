public class Solution
{
    const int K = 2;

    public int LengthOfLongestSubstringTwoDistinct(string s)
    {
        var result = 0;
        var chars = new Dictionary<char, int>();

        for (int beg = 0, end = 0; end < s.Length; end++)
        {
            chars[s[end]] = chars.GetValueOrDefault(s[end]) + 1;

            while (chars.Count > K)
            {
                if (--chars[s[beg]] == 0)
                    chars.Remove(s[beg]);

                beg += 1;
            }

            result = Math.Max(result, end - beg + 1);
        }

        return result;
    }
}