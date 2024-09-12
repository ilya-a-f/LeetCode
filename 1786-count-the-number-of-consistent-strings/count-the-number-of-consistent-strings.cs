public class Solution
{
    public int CountConsistentStrings(string allowed, string[] words) =>
        words.Count(word => word.All(allowed.Contains));
}