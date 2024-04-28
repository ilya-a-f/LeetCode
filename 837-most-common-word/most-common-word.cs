public class Solution
{
    public const string separators = " !?',;.";

    public string MostCommonWord(string paragraph, string[] banned) => paragraph
        .Split(separators.ToCharArray())
        .Where(word => word != string.Empty)
        .Select(word => word.ToLower())
        .GroupBy(word => word)
        .ExceptBy(banned, gr => gr.Key)
        .MaxBy(gr => gr.Count()).Key;
}