public class Solution
{
    public string SortSentence(string s) => 
        string.Join(" ", s.Split()
        .OrderBy(w => w[^1])
        .Select(w => w[..^1]));
}