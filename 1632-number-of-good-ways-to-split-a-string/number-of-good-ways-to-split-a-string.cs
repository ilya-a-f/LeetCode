public class Solution
{
    public int NumSplits(string s)
    {
        var result = 0;
        var freqR = new Dictionary<char, int>();
        var freqL = new Dictionary<char, int>();

        foreach (var c in s)
            freqR[c] = freqR.GetValueOrDefault(c) + 1;

        freqL.EnsureCapacity(freqR.Count);

        foreach (var c in s)
        {
            if (!freqL.TryAdd(c, 1))
                freqL[c]++;

            if (--freqR[c] == 0)
                freqR.Remove(c);

            if (freqL.Count == freqR.Count)
                result++;
        }

        return result;
    }
}