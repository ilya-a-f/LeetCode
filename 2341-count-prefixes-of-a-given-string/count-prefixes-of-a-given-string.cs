public class Solution
{
    public int CountPrefixes(string[] words, string s) => words.Count(s.StartsWith);
}