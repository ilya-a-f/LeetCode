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
            var length = 0;
            var goodChars = 0;
            var freq = new Dictionary<char, int>();

            for (int beg = 0, end = 0; end < s.Length; end++)
            {
                freq.TryAdd(s[end], 0);

                if (++freq[s[end]] == k)
                    goodChars += 1;

                for (; freq.Count > chars; beg++)
                {
                    if (freq[s[beg]] == k)
                        goodChars -= 1;

                    if (--freq[s[beg]] == 0)
                        freq.Remove(s[beg]);
                }

                if (goodChars == chars)
                    length = Math.Max(length, end - beg + 1);
            }

            return length;
        }
    }
}