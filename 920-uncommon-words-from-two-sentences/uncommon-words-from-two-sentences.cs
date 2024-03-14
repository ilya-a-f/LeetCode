public class Solution
{
    public string[] UncommonFromSentences(string s1, string s2) =>
        Enumerable.Empty<string>()
            .Concat(s1.Split())
            .Concat(s2.Split())
            .GroupBy(word => word)
            .Where(gr => gr.Count() == 1)
            .Select(gr => gr.Key)
            .ToArray();
}