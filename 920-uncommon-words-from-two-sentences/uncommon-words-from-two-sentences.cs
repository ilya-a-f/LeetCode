public class Solution
{
    public string[] UncommonFromSentences(string s1, string s2)
    {
        var result = new HashSet<string>();
        var dict = new Dictionary<string, bool>();

        foreach (var word in s1.Split().Concat(s2.Split()))
            dict[word] = !dict.ContainsKey(word) ?
                result.Add(word) : result.Remove(word);

        return [..result];
    }
}