public class Solution
{
    public int MinimumDeletions(string word, int k)
    {
        var dict = new Dictionary<char, int>();

        foreach (var c in word)
            dict[c] = dict.GetValueOrDefault(c) + 1;
        
        var freqs = dict.Values.Order().ToArray();
        var result = int.MaxValue;
        var deleted = 0;

        for (var i = 0; i < freqs.Length; i++)
        {
            var freq = freqs[i];
            var curr = freqs.Sum(f => Math.Max(0, f - freq - k));
            result = Math.Min(result, deleted + curr);
            deleted += freq;
        }

        return result;
    }
}