public class Solution
{
    public bool IsAcronym(IList<string> words, string s) =>
        s.Length == words.Count && words.Zip(s).All(p => p.First[0] == p.Second);
}