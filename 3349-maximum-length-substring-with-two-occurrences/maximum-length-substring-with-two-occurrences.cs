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
                var ch = s[i];
                freq[ch] = freq.GetValueOrDefault(ch) + 1;

                if (freq[ch] <= 2)
                    maxLength = Math.Max(i - start + 1, maxLength);
                else
                    break;
            }
        }

        return maxLength;
    }
}