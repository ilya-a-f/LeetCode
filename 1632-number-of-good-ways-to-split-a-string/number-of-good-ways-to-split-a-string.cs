public class Solution
{
    public int NumSplits(string s)
    {
        var result = 0;
        var counter = s.CountBy(c => c);
        var freqL = new Dictionary<char, int>();
        var freqR = new Dictionary<char, int>(counter);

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