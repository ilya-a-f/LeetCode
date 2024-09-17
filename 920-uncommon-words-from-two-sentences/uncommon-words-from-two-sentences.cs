public class Solution
{
    public string[] UncommonFromSentences(string s1, string s2)
    {
        var common = new HashSet<string>();
        var uncommon = new HashSet<string>();
        Process(s1);
        Process(s2);
        return [..uncommon];

        void Process(string s)
        {
            foreach (var word in s.Split())
                _ = common.Add(word) ? uncommon.Add(word) : uncommon.Remove(word);
        }
    }
}