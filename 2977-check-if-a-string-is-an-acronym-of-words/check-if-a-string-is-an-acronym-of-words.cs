public class Solution
{
    public bool IsAcronym(IList<string> words, string s) =>
        string.Concat(words.Select(w => w[0])) == s;
        // s.Length == words.Count && words.Zip(s).All(p => p.First[0] == p.Second);
}