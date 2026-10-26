using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int MaxSameLengthRuns(string s)
    {
        var run = 1;
        var result = 0;
        var freq = new Dictionary<int, int>();

        for (var i = 0; i < s.Length; i++)
        {
            if (i + 1 < s.Length && s[i + 1] == s[i])
            {
                run += 1;
                continue;
            }

            ref var count = ref GetValueRefOrAddDefault(freq, run, out _);
            result = Math.Max(++count, result);
            run = 1;
        }

        return result;
    }
}