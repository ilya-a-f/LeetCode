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
            if (!dict.TryGetValue(pair[0], out var set1))
                dict[pair[0]] = set1 = new();
            
            if (!dict.TryGetValue(pair[1], out var set2))
                dict[pair[1]] = set2 = new();

            set1.Add(pair[1]);
            set2.Add(pair[0]);
        }

        foreach (var (s1, s2) in sentence1.Zip(sentence2))
        {
            if (s1 == s2)
                continue;
            
            if (dict.GetValueOrDefault(s1)?.Contains(s2) != true)
                return false;
        }

        return true;
    }
}