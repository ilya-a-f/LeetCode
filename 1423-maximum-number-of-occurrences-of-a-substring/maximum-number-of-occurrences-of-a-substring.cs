public class Solution
{
    public int MaxFreq(string s, int maxLetters, int minSize, int maxSize)
    {
        var result = 0;
        var freq = new Dictionary<int, int>();
        var dict = new Dictionary<string, int>();

        for (var i = 0; i < s.Length; i++)
        {
            freq[s[i]] = freq.GetValueOrDefault(s[i]) + 1;

            if (i >= minSize && --freq[s[i - minSize]] == 0)
                freq.Remove(s[i - minSize]);

            if (i >= minSize - 1 && freq.Count <= maxLetters)
            {
                var sub = s.Substring(i - minSize + 1, minSize);
                dict[sub] = dict.GetValueOrDefault(sub) + 1;
                result = Math.Max(result, dict[sub]);
            }
        }

        return result;
    }
}