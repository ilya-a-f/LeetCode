public class Solution 
{
    public int LongestStrChain(string[] words)
    {
        var lengths = words.ToLookup(w => w.Length);
        var minLength = words.Min(w => w.Length);
        var cache = new Dictionary<string, int>();
        return words.Max(w => Dfs(w, 1));

        int Dfs(string curr, int length)
        {
            if (cache.TryGetValue(curr, out var maxChain))
                return maxChain;

            foreach (var next in lengths[curr.Length + 1])
            {
                if (!IsPredcessor(curr, next))
                    continue;

                var chain = Dfs(next, length + 1);
                maxChain = Math.Max(chain, maxChain);
            }

            return cache[curr] = maxChain + 1;
        }
    }

    bool IsPredcessor(string wordA, string wordB)
    {
        if (wordB.Length != wordA.Length + 1)
            return false;
        
        var i = 0;
        var inserted = 0;

        foreach (var c in wordB)
        {
            if (i == wordA.Length || wordA[i] != c)
                inserted += 1;
            else
                i++;
        }

        return inserted == 1;
    }
}