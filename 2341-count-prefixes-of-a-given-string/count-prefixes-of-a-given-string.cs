public class Solution
{
    public int CountPrefixes(string[] words, string s) =>
        words.Count(word => s.StartsWith(word));
}