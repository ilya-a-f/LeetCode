public class Solution
{
    public int CountConsistentStrings(string allowed, string[] words) =>
        words.Count(w => w.All(allowed.Contains));
}