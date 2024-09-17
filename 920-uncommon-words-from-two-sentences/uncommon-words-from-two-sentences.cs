public class Solution
{
    public string[] UncommonFromSentences(string s1, string s2)
    {
        var result = new HashSet<string>();
        var common = new Dictionary<string, bool>();
        Process(s1);
        Process(s2);
        return [..result];

        void Process(string s)
        {
            foreach (var word in s.Split())
                common[word] = common.ContainsKey(word) ?
                    result.Remove(word) : result.Add(word);
        }
    }
}