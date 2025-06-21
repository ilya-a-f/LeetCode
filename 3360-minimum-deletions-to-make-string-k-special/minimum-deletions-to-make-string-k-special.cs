public class Solution
{
    public int MinimumDeletions(string word, int k)
    {
        var dict = word.GroupBy(c => c)
            .ToDictionary(g => g.Key, g => g.Count());
        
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