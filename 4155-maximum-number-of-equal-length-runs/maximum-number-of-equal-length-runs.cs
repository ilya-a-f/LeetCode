using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int MaxSameLengthRuns(string s)
    {
        var len = 1;
        var result = 0;
        var freq = new Dictionary<int, int>();

        for (var i = 1; i <= s.Length; i++)
        {
            if (i < s.Length && s[i] == s[i - 1])
            {
                len += 1;
                continue;
            }

            ref var count = ref GetValueRefOrAddDefault(freq, len, out _);
            result = Math.Max(++count, result);
            len = 1;
        }

        return result;
    }
}