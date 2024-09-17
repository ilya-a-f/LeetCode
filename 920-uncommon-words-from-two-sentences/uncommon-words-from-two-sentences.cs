public class Solution
{
    public string[] UncommonFromSentences(string s1, string s2)
    {
        var result = new HashSet<string>();
        var uncommon = new Dictionary<string, bool>();

        foreach (var word in s1.Split().Concat(s2.Split()))
            uncommon[word] = !uncommon.ContainsKey(word) ?
                result.Add(word) : result.Remove(word);

        return [..result];
    }
}