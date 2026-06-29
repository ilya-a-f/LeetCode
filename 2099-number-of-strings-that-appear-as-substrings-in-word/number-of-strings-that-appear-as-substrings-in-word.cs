public class Solution
{
    public int NumOfStrings(string[] patterns, string word) =>
        patterns.Count(word.Contains);
}