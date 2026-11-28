public class Solution
{
    public int NumSplits(string s)
    {
        var result = 0;
        var freqL = new Dictionary<char, int>();
        var freqR = s.CountBy(c => c).ToDictionary();

        foreach (var c in s)
        {
            if (!freqL.TryAdd(c, 1))
                freqL[c] += 1;

            if (--freqR[c] == 0)
                freqR.Remove(c);

            if (freqL.Count == freqR.Count)
                result += 1;
        }

        return result;
    }
}