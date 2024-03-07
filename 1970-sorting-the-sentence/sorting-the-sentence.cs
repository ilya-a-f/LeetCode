public class Solution
{
    public string SortSentence(string s) => s
        .Split()
        .OrderBy(w => w[^1])
        .Select(w => w[..^1])
        .Aggregate((a, w) => a + " " + w);
}