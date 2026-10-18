public class Solution 
{
    public int LongestStrChain(string[] words)
    {
        var cache = new Dictionary<string, int>();
        var lengths = words.GroupBy(w => w.Length)
            .ToDictionary(g => g.Key, g => g.ToList());
        var successors = new Dictionary<string, List<string>>();

        foreach (var word in words)
            successors.TryAdd(word, new());
        
        foreach (var word in words)
        {
            for (var i = 0; i < word.Length; i++)
            {
                var candidate = word.Remove(i, 1);
                if (successors.TryGetValue(candidate, out var list))
                    list.Add(word);
            }
        }

        return words.Max(w => Dfs(w, 1));

        int Dfs(string curr, int length)
        {
            if (cache.TryGetValue(curr, out var maxChain))
                return maxChain;

            foreach (var next in successors[curr])
            {
                if (IsPredcessor(curr, next))
                {
                    var chain = Dfs(next, length + 1);
                    maxChain = Math.Max(chain, maxChain);
                }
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