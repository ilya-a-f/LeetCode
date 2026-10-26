using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int MaxSameLengthRuns(string s)
    {
        var result = 0;
        var freq = new Dictionary<int, int>();

        for (int i = 1, run = 1; i <= s.Length; i++)
        {
            if (i < s.Length && s[i - 1] == s[i])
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