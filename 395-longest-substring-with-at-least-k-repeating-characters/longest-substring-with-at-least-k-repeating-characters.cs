public class Solution
{
    public int LongestSubstring(string s, int k)
    {
        var result = 0;
        var size = 'z' - 'a' + 1;

        for (var chars = 1; chars <= size; chars++)
        {
            var length = LongestSubstringWithChars(chars);
            result = Math.Max(result, length);
        }

        return result;

        int LongestSubstringWithChars(int chars)
        {
            var maxLength = 0;
            var goodChars = 0;
            var diffChars = 0;
            Span<int> freq = stackalloc int['z' + 1];

            for (int beg = 0, end = 0; end < s.Length; end++)
            {
                freq[s[end]] += 1;
                diffChars += freq[s[end]] == 1 ? 1 : 0;
                goodChars += freq[s[end]] == k ? 1 : 0;

                for (; diffChars > chars; beg++)
                {
                    goodChars -= freq[s[beg]] == k ? 1 : 0;
                    diffChars -= freq[s[beg]] == 1 ? 1 : 0;
                    freq[s[beg]] -= 1;
                }

                if (goodChars == chars && diffChars == chars)
                    maxLength = Math.Max(maxLength, end - beg + 1);
            }

            return maxLength;
        }
    }
}