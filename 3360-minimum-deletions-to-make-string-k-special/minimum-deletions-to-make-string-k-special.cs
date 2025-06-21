public class Solution
{
    public int MinimumDeletions(string word, int k)
    {
        var freqs = new int['z' + 1];

        foreach (var c in word)
            freqs[c] += 1;
        
        Array.Sort(freqs);
        var result = int.MaxValue;
        var deleted = 0;

        for (var i = 0; i < freqs.Length; i++)
        {
            var curr = 0;

            for (var j = i; j < freqs.Length; j++)
                curr += Math.Max(0, freqs[j] - freqs[i] - k);

            result = Math.Min(result, deleted + curr);
            deleted += freqs[i];
        }

        return result;
    }
}