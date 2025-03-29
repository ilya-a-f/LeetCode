public class Solution
{
    public string[] UncommonFromSentences(string s1, string s2)
    {
        var result = new HashSet<string>();
        var unique = new HashSet<string>();
        UncommonFromSentence(s1);
        UncommonFromSentence(s2);
        return result.ToArray();

        void UncommonFromSentence(string s)
        {
            foreach (var w in s.Split())
            {
                var t = unique.Add(w) && result.Add(w) || result.Remove(w);
            }
        }
    }
}