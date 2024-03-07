public class Solution
{
    public string SortSentence(string s) => s
        .Split()
        .OrderBy(w => w[^1])
        .Select(w => w[..^1])
        .Aggregate((r, w) => r + " " + w);
}