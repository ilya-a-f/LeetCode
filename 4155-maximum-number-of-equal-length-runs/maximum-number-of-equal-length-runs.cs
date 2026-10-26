public class Solution
{
    public int MaxSameLengthRuns(string s)
    {
        var len = 1;
        var result = 0;
        var freq = new Dictionary<int, int>();

        for (var i = 1; i < s.Length; i++)
        {
            if (s[i] != s[i - 1])
            {
                freq[len] = freq.GetValueOrDefault(len) + 1;
                result = Math.Max(freq[len], result);
                len = 1;
            }
            else
                len += 1;
        }

        freq[len] = freq.GetValueOrDefault(len) + 1;
        result = Math.Max(freq[len], result);
        return result;
    }
}