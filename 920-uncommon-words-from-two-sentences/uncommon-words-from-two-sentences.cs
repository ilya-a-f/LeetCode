public class Solution
{
    public string[] UncommonFromSentences(string s1, string s2)
    {
        var dict = new Dictionary<string, bool>();
        var result = new HashSet<string>();
        
        foreach (var word in s1.Split())        
            dict[word] = !dict.ContainsKey(word) ? result.Add(word) : result.Remove(word);

        foreach (var word in s2.Split())
            dict[word] = !dict.ContainsKey(word) ? result.Add(word) : result.Remove(word);

        return [..result];
    }
}