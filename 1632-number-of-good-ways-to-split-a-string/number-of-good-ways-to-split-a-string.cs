public class Solution
{
    public int NumSplits(string s)
    {
        var result = 0;
        var counter = s.CountBy(c => c);
        var freqR = new Dictionary<char, int>(counter);
        var freqL = new Dictionary<char, int>(freqR.Count);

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