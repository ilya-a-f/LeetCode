public class Solution
{
    public bool AreSentencesSimilar(
        string[] sentence1, string[] sentence2, IList<IList<string>> similarPairs)
    {
        if (sentence1.Length != sentence2.Length)
            return false;

        var dict = new Dictionary<string, HashSet<string>>();
        
        foreach (var pair in similarPairs)
        {
            dict.TryAdd(pair[0], new());
            dict.TryAdd(pair[1], new());
            dict[pair[0]].Add(pair[1]);
            dict[pair[1]].Add(pair[0]);
        }

        foreach (var (s1, s2) in sentence1.Zip(sentence2))
        {
            if (s1 == s2)
                continue;

            if (dict.TryGetValue(s1, out var list) && list.Contains(s2))
                continue;
            
            return false;
        }

        return true;
    }
}