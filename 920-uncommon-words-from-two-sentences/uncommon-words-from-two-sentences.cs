public class Solution
{
    public string[] UncommonFromSentences(string s1, string s2)
    {
        var result = new HashSet<string>();
        var common = new Dictionary<string, bool>();

        foreach (var word in s1.Split().Concat(s2.Split()))
            common[word] = common.ContainsKey(word) ?
                result.Remove(word) : result.Add(word);

        return [..result];
    }
}