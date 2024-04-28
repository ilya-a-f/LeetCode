public class Solution
{
    public string MostCommonWord(string paragraph, string[] banned) => paragraph
        .Split("!?',;. ".ToCharArray(), StringSplitOptions.RemoveEmptyEntries)
        .Select(word => word.ToLower())
        .GroupBy(word => word)
        .OrderByDescending(gr => gr.Count())
        .ExceptBy(banned, gr => gr.Key)
        .Select(gr => gr.Key)
        .First();
}