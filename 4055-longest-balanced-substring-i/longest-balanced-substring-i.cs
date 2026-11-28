public class Solution
{
    public int LongestBalanced(string s)
    {
        var result = 0;
        var n = s.Length;
        var freqs = new Dictionary<char, int>();

        for (var i = 0; i < n; i++)
        {
            freqs.Clear();
            var maxFreq = 0;

            for (var j = i; j < n; j++)
            {
                freqs.TryAdd(s[j], 0);
                var f = freqs[s[j]] += 1;
                maxFreq = Math.Max(f, maxFreq);
                var length = j - i + 1;

                if (length == freqs.Count * maxFreq)
                    result = Math.Max(result, length);
            }
        }

        return result;
    }
}