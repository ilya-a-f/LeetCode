public class Solution
{
    public int MaximumLengthSubstring(string s)
    {
        var maxLength = 0;
        var freq = new Dictionary<char, int>();

        for (var start = 0; start < s.Length; start++)
        {
            freq.Clear();

            for (var i = start; i < s.Length; i++)
            {
                if (freq.TryGetValue(s[i], out var f) && f >= 2)
                    break;

                freq[s[i]] = f + 1;
                maxLength = Math.Max(i - start + 1, maxLength);
            }
        }

        return maxLength;
    }
}