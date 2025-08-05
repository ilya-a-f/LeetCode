public class Solution
{
    public int MaxFreq(string s, int maxLetters, int minSize, int maxSize)
    {
        var maxFreq = 0;
        var chars = new Dictionary<char, int>();
        var freqs = new Dictionary<string, int>();

        for (var i = 0; i < s.Length; i++)
        {
            chars[s[i]] = chars.GetValueOrDefault(s[i]) + 1;

            if (i >= minSize && --chars[s[i - minSize]] == 0)
            {
                chars.Remove(s[i - minSize]);
            }

            if (i >= minSize - 1 && chars.Count <= maxLetters)
            {
                var sub = s.Substring(i - minSize + 1, minSize);
                var freq = freqs.GetValueOrDefault(sub) + 1;
                maxFreq = Math.Max(freq, maxFreq);
                freqs[sub] = freq;
            }
        }

        return maxFreq;
    }
}