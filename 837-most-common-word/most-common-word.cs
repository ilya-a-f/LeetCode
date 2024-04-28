public class Solution
{
    public string MostCommonWord(string paragraph, string[] banned) => paragraph
        .Split("!?',;. ".ToCharArray(), StringSplitOptions.RemoveEmptyEntries)
        .Select(word => word.ToLower())
        .GroupBy(word => word)
        .ExceptBy(banned, gr => gr.Key)
        .MaxBy(gr => gr.Count())
        .First();
}