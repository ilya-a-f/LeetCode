public class Solution
{
    public bool AreSentencesSimilar(
        string[] sentence1, string[] sentence2, IList<IList<string>> similarPairs)
    {
        if (sentence1.Length != sentence2.Length)
            return false;

        var dict = new Dictionary<string, HashSet<string>>();
        AddToDictionary(similarPairs.Select(s => (s[0], s[1])));
        AddToDictionary(sentence1.Select(s => (s, s)));
        AddToDictionary(sentence2.Select(s => (s, s)));

        foreach (var (s1, s2) in sentence1.Zip(sentence2))
        {
            if (dict.TryGetValue(s1, out var list) && list.Contains(s2))
                continue;
            
            return false;
        }

        return true;

        void AddToDictionary(IEnumerable<(string, string)> words)
        {
            foreach (var (w1, w2) in words)
            {
                if (!dict.TryGetValue(w1, out var list1))
                    dict[w1] = list1 = new();

                list1.Add(w2);

                if (!dict.TryGetValue(w2, out var list2))
                    dict[w2] = list2 = new();
                
                list2.Add(w1);
            }
        }
    }
}